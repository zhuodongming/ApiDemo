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
            resourceApi.MapPost("Upload", (IFormFile file) =>
            {
                var aaa = file.Length;

            }).DisableAntiforgery();//禁用防伪验证

            //resourceApi.MapPost(nameof(ResourceService.Create), ResourceService.Create);
            //resourceApi.MapPut(nameof(ResourceService.Update), ResourceService.Update);
            //resourceApi.MapDelete(nameof(ResourceService.Delete), ResourceService.Delete);
        }
    }
}
