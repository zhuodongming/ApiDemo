using ApiDemo.Api.Admin.Account;
using ApiDemo.Api.Admin.Common;

namespace ApiDemo.Api.Admin
{
    /// <summary>
    /// 管理Api基类
    /// </summary>
    public class AdminApiBase
    {
        /// <summary>
        /// 注册管理Api
        /// </summary>
        public static void RegisterApis(WebApplication app)
        {
            var routeGroup = app.MapGroup("api/admin").WithGroupName("AdminApi");

            AccountAdminApi.RegisterApis(routeGroup);
            ResourceAdminApi.RegisterApis(routeGroup);
        }
    }
}
