using ApiDemo.Api.ExceptionHandlers;
using ApiDemo.Api.Middlewares;
using ApiDemo.Service;
using DotNetCore.CAP;
using FreeSql;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;

namespace ApiDemo.Api;

/// <summary>
/// ApiDemo.Api程序入口
/// </summary>
public class Program
{
    /// <summary>
    /// 应用程序入口
    /// </summary>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateSlimBuilder(args);
        var config = builder.Configuration;

        // Serilog：替换默认日志（配置见 appsettings.json 的 Serilog 节）
        builder.Services.AddSerilog((services, lc) => lc
            .ReadFrom.Configuration(config)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        // 增加HttpContextAccessor服务
        builder.Services.AddHttpContextAccessor();

        // Mysql
        var mysqlConnStr = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");


        // FreeSql 的日志交给 Serilog（SourceContext 为 FreeSql）
        var sqlLogger = new Serilog.Extensions.Logging.SerilogLoggerFactory();
        var freeSqlBuilder = new FreeSql.FreeSqlBuilder()
               .UseConnectionString(FreeSql.DataType.MySql, mysqlConnStr)
               .UseMonitorCommand(cmd => sqlLogger.CreateLogger<IFreeSql>()
                   .LogInformation("SQL {CommandText}", cmd.CommandText));

        // 生产环境时需禁用
        freeSqlBuilder.UseAutoSyncStructure(true); //自动同步实体结构到数据库，只有CRUD时才会生成表

        IFreeSql fsql = freeSqlBuilder.Build();

        // 软删除全局过滤器
        fsql.GlobalFilter.Apply<ApiDemo.Service.Domain.IFullAuditableEntity<long>>("SoftDelete", a => !a.IsDeleted);

        // 审计字段自动填值（新增写入创建信息，修改写入最后修改信息）
        var auditFieldsHandler = new ApiDemo.Service.AuditFieldsHandler();
        fsql.Aop.AuditValue += auditFieldsHandler.AuditValue;

        builder.Services.AddSingleton<IFreeSql>(fsql);
        builder.Services.AddFreeRepository();
        builder.Services.AddScoped<IUnitOfWorkManager, UnitOfWorkManager>();

        // CAP：MySQL 持久化，Redis Streams 作为消息传输
        var redisConnStr = config.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' not found.");

        builder.Services.AddCap(options =>
        {
            options.UseMySql(mysqlConnStr);
            options.UseRedis(redisConnStr);
            options.UseDashboard();
        });
        builder.Services.AddScoped<DemoCapSubscriber>();

        // 添加输出缓存
        builder.Services.AddOutputCache(options =>
        {
            options.AddPolicy("OpenApiCachePolicy", policy => policy.Expire(TimeSpan.FromDays(30)));//专用于swagger的缓存策略
        });

        builder.Services.AddProblemDetails();

        // 全局异常拦截器 TODO:改为中间件省事
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        // 注册认证 + 授权服务
        builder.Services.AddAuthentication()
            .AddJwtBearer(opt =>
            {
                // 可以直接指定 Authority（OIDC 元地址，优先自动拉取公钥）
                // opt.Authority = "https://idp.example.com";
                // opt.Audience = "my-api";

                opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = "https://demo-issuer",
                    ValidAudience = "demo-api",
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes("ThisIsASuperSecretKey1234567890123456")
                    )
                };
            });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("AdminApi", policy => policy.RequireClaim("Scopes", "ApiDemo.AdminApi"))
            .AddPolicy("OpenApi", policy => policy.RequireClaim("Scopes", "ApiDemo.OpenApi"));

        // 启用 Minimal API 入参校验
        builder.Services.AddValidation();

        // OpenApi接口文档配置
        builder.Services.AddOpenApi("AdminApi", opts =>
        {
            //opts.AddSchemaTransformer((schema, ctx, ct) =>
            //{
            //    if (ctx.JsonTypeInfo.Type == typeof(IFormFile))
            //    {
            //        schema.Type = JsonSchemaType.String;
            //        schema.Format = "binary";
            //        schema.Properties.Clear();
            //    }
            //    return Task.CompletedTask;
            //});
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "AdminApi";
        });
        builder.Services.AddOpenApi("OpenApi", opts =>
        {
            //opts.AddSchemaTransformer((schema, ctx, ct) =>
            //{
            //    if (ctx.JsonTypeInfo.Type == typeof(IFormFile))
            //    {
            //        schema.Type = JsonSchemaType.String;
            //        schema.Format = "binary";
            //        schema.Properties.Clear();
            //    }
            //    return Task.CompletedTask;
            //});
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "OpenApi";
        });

        // 依赖注入
        //builder.Services.AddScoped<IAccountService, AccountService>();

        WebApplication app = builder.Build();

        // 缓存
        app.UseOutputCache();

        app.UseSerilogRequestLogging(); // HTTP 请求摘要日志（Method、Path、StatusCode、耗时）

        //使用异常处理（放在报文日志之前，异常由全局处理器记录到 Serilog）
        app.UseExceptionHandler();

        // 请求/响应报文日志中间件
        app.UseMiddleware<LogMiddleware>();

        //// 认证 授权 AddAuthentication已经加
        //app.UseAuthentication();
        //app.UseAuthorization();

        // Minimal Api 注册
        app.RegisterApis();

        // 分环境配置
        if (!app.Environment.IsProduction())
        {
            //Swagger接口文档配置
            app.MapOpenApi("/api/{documentName}.json")
            .CacheOutput("OpenApiCachePolicy");

            app.UseSwaggerUI(options =>
            {
                options.RoutePrefix = "api/swagger";
                options.SwaggerEndpoint("/api/AdminApi.json", "管理Api");
                options.SwaggerEndpoint("/api/OpenApi.json", "开放Api");
            });
        }

        app.Use(async (context, next) =>
        {
            TransactionalAttribute.SetServiceProvider(context.RequestServices);
            await next();
        });

        app.Run();
    }

    /// <summary>
    /// 添加OpenApi接口文档
    /// </summary>
    protected void AddOpenApi(IServiceCollection services)
    {
        services.AddOpenApi("AdminApi", opts =>
        {
            //opts.AddSchemaTransformer((schema, ctx, ct) =>
            //{
            //    if (ctx.JsonTypeInfo.Type == typeof(IFormFile))
            //    {
            //        schema.Type = JsonSchemaType.String;
            //        schema.Format = "binary";
            //        schema.Properties.Clear();
            //    }
            //    return Task.CompletedTask;
            //});
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "AdminApi";
        });

        services.AddOpenApi("OpenApi", opts =>
        {
            //opts.AddSchemaTransformer((schema, ctx, ct) =>
            //{
            //    if (ctx.JsonTypeInfo.Type == typeof(IFormFile))
            //    {
            //        schema.Type = JsonSchemaType.String;
            //        schema.Format = "binary";
            //        schema.Properties.Clear();
            //    }
            //    return Task.CompletedTask;
            //});
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "OpenApi";
        });

    }
}
