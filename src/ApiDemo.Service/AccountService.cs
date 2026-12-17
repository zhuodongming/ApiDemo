using ApiDemo.Service.Domain;
using FreeSql;
using System.ComponentModel.DataAnnotations;

namespace ApiDemo.Service
{
    /// <summary>
    /// 账户服务
    /// </summary>
    public class AccountService
    {
        /// <summary>
        /// 登录
        /// </summary>
        public static async Task<LoginOutput> Login(LoginInput input, IBaseRepository<Customer> customerRepository)
        {
            var customer = await customerRepository.Where(a => a.CustomerCode == input.UserName).FirstAsync();
            if (customer == null)
                return new LoginOutput(false, string.Empty);

            return new LoginOutput(true, customer.CustomerName);
        }

        /// <summary>
        /// 登出
        /// </summary>
        public static string Logout()
        {
            return "登出成功";
        }
    }

    /// <summary>
    /// 登录输入
    /// </summary>
    public class LoginInput
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Required]
        public string? Password { get; set; }
    }


    /// <summary>
    /// 登录输出
    /// </summary>
    /// <param name="Success"></param>
    /// <param name="UserName"></param>
    public record LoginOutput(bool Success, string? UserName);
}
