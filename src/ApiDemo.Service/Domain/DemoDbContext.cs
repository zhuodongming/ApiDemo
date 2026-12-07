using Microsoft.EntityFrameworkCore;

namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 演示数据库上下文
    /// </summary>
    public class DemoDbContext(DbContextOptions<DemoDbContext> options) : DbContext(options)
    {
        ///
        public DbSet<Customer> Customer { get; set; }
    }
}
