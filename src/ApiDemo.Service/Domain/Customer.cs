using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 客户
    /// </summary>
    [Table(nameof(Customer))]
    public class Customer
    {
        /// <summary>
        /// 客户编码
        /// </summary>
        [Required, MaxLength(100)]
        [Key]
        public string? CustomerCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Required, MaxLength(100)]
        public string? CustomerName { get; set; }
    }
}
