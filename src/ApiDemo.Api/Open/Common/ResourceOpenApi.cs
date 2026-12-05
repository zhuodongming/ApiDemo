namespace ApiDemo.Api.Open.Common
{
    /// <summary>
    /// 资源开放Api
    /// </summary>
    public class ResourceOpenApi
    {
        /// <summary>
        /// 注册资源开放Api
        /// </summary>
        public static void RegisterApis(RouteGroupBuilder routeGroupBuilder)
        {
            var resourceApi = routeGroupBuilder.MapGroup("Resource")
                .WithTags("资源管理");//swagger方法组

            resourceApi.MapPost("Query", () => "查询资源开放");

            //resourceApi.MapPost(nameof(ResourceService.Create), ResourceService.Create);
            //resourceApi.MapPut(nameof(ResourceService.Update), ResourceService.Update);
            //resourceApi.MapDelete(nameof(ResourceService.Delete), ResourceService.Delete);
        }
    }
}
