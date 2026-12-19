using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 客户
    /// </summary>
    [Table(nameof(Customer))]
    public class Customer : AuditableEntity<long>
    {
        /// <summary>
        /// 客户编码
        /// </summary>
        [Required, MaxLength(100)]
        [Key]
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
    /// 客户扩展信息
    /// </summary>
    public class CustomerExtend
    {
        /// <summary>
        /// 地址
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string? Telephone { get; set; }
    }
}
