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

        //// 输出缓存配置
        //builder.Services.AddOutputCache(options =>
        //{
        //    options.AddBasePolicy(policy => policy.Expire(TimeSpan.FromMinutes(10)));
        //});

        // 启用 Minimal API 入参校验
        builder.Services.AddValidation();

        // OpenApi接口文档配置
        builder.Services.AddOpenApi("AdminApi", opts =>
        {
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "AdminApi";
        });
        builder.Services.AddOpenApi("OpenApi", opts =>
        {
            opts.ShouldInclude = desc => desc.GroupName == null || desc.GroupName == "OpenApi";
        });

        // 依赖注入
        //builder.Services.AddScoped<IAccountService, AccountService>();

        WebApplication app = builder.Build();

        // 输出缓存中间件
        //app.UseOutputCache();

        // Minimal Api 注册
        app.RegisterApis();

        // 分环境配置
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
        {
            //Swagger接口文档配置
            app.MapOpenApi("/api/{documentName}.json");
            //.CacheOutput();

            app.UseSwaggerUI(options =>
            {
                options.RoutePrefix = "api/swagger";
                options.SwaggerEndpoint("/api/AdminApi.json", "管理Api");
                options.SwaggerEndpoint("/api/OpenApi.json", "开放Api");
            });
        }

        app.Run();
    }
}
