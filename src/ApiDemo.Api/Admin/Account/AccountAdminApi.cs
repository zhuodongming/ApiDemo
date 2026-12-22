using ApiDemo.Service;
using ApiDemo.Service.Domain;
using FreeSql;

namespace ApiDemo.Api.Admin.Account
{
    /// <summary>
    /// 账户管理Api
    /// </summary>
    public class AccountAdminApi
    {
        /// <summary>
        /// 注册账户管理Api
        /// </summary>
        public static void RegisterApis(RouteGroupBuilder routeGroupBuilder)
        {
            var loginApi = routeGroupBuilder.MapGroup("Account")
                .WithTags("账户管理")//swagger方法组
                .AllowAnonymous();//接口禁用验证

            loginApi.MapPost(nameof(AccountService.Login), AccountService.Login);
            loginApi.MapPost(nameof(AccountService.Logout), AccountService.Logout);
            loginApi.MapPost(nameof(CustomerService.Create), CustomerService.Create);
            loginApi.MapPost(nameof(CustomerService.Update), CustomerService.Update);
            loginApi.MapPost(nameof(CustomerService.Delete), CustomerService.Delete);
        }
    }
}
