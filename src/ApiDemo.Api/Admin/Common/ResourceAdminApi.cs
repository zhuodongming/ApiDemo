using Microsoft.AspNetCore.Mvc;

namespace ApiDemo.Api.Admin.Common
{
    /// <summary>
    /// 资源管理Api
    /// </summary>
    public class ResourceAdminApi
    {
        /// <summary>
        /// 注册资源管理Api
        /// </summary>
        public static void RegisterApis(RouteGroupBuilder routeGroupBuilder)
        {
            var resourceApi = routeGroupBuilder.MapGroup("Resource")
                .WithTags("资源管理")
                .AllowAnonymous();

            resourceApi.MapPost("Query", () =>
            {
                return "查询资源管理";
            })
                ;
            resourceApi.MapPost(nameof(Upload), Upload)
                .ExcludeFromDescription()//排除生成swagger
                .DisableAntiforgery();//禁用防伪验证


            //resourceApi.MapPost(nameof(ResourceService.Create), ResourceService.Create);
            //resourceApi.MapPut(nameof(ResourceService.Update), ResourceService.Update);
            //resourceApi.MapDelete(nameof(ResourceService.Delete), ResourceService.Delete);
        }

        /// <summary>
        /// 上传
        /// </summary>
        public static string Upload([FromForm] IFormFile file)
        {
            var aaa = file.Length;

            return "上传成功";
        }
    }
}
