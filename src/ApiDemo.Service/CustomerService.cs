using ApiDemo.Service.Domain;
using FreeSql;
using System.ComponentModel.DataAnnotations;

namespace ApiDemo.Service
{
    /// <summary>
    /// 客户服务
    /// </summary>
    public class CustomerService
    {
        /// <summary>
        /// 新增客户
        /// </summary>
        /// <param name="input">新增客户入参</param>
        /// <param name="customerRepository">客户仓储</param>
        /// <returns>影响行数（客户编码已存在时返回 0）</returns>
        [Transactional]
        public static async Task<int> Create(CreateCustomerInput input, IBaseRepository<Customer> customerRepository)
        {
            input.Extend ??= new();
            var exists = await customerRepository.Where(a => a.CustomerCode == input.CustomerCode).AnyAsync();
            if (exists)
                return 0;

            var customer = new Customer
            {
                CustomerCode = input.CustomerCode,
                CustomerName = input.CustomerName,
                Extend = new CustomerExtend
                {
                    Address = input.Extend.Address,
                    Telephone = input.Extend.Telephone
                }
            };

            var inserted = await customerRepository.InsertAsync(customer);
            return inserted == null ? 0 : 1;
        }

        /// <summary>
        /// 修改客户
        /// </summary>
        /// <param name="input">修改客户入参</param>
        /// <param name="customerRepository">客户仓储</param>
        /// <returns>影响行数（客户不存在时返回 0）</returns>
        public static async Task<int> Update(UpdateCustomerInput input, IBaseRepository<Customer> customerRepository)
        {
            input.Extend ??= new();
            var customer = await customerRepository.Where(a => a.CustomerCode == input.CustomerCode).FirstAsync();
            if (customer == null)
                return 0;

            customer.CustomerName = input.CustomerName;
            customer.Extend.Address = input.Extend.Address;
            customer.Extend.Telephone = input.Extend.Telephone;

            return await customerRepository.UpdateAsync(customer);
        }

        /// <summary>
        /// 删除客户（软删除，扩展方法转为置 IsDeleted = true 的更新）
        /// </summary>
        /// <param name="customerCode">客户编码</param>
        /// <param name="customerRepository">客户仓储</param>
        /// <returns>影响行数（客户不存在时返回 0）</returns>
        public static async Task<int> Delete(string customerCode, IBaseRepository<Customer> customerRepository)
        {
            return await customerRepository.SoftDeleteAsync(a => a.CustomerCode == customerCode);
        }
    }

    /// <summary>
    /// 新增客户输入
    /// </summary>
    public class CreateCustomerInput
    {
        /// <summary>
        /// 客户编码
        /// </summary>
        [Required, MaxLength(100)]
        public string? CustomerCode { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Required, MaxLength(100)]
        public string? CustomerName { get; set; }

        /// <summary>
        /// 扩展
        /// </summary>
        public CustomerExtend Extend { get; set; } = new();
    }

    /// <summary>
    /// 修改客户输入
    /// </summary>
    public class UpdateCustomerInput
    {
        /// <summary>
        /// 客户编码
        /// </summary>
        [Required, MaxLength(100)]
        public string? CustomerCode { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Required, MaxLength(100)]
        public string? CustomerName { get; set; }

        /// <summary>
        /// 扩展
        /// </summary>
        public CustomerExtend Extend { get; set; } = new();
    }
}
