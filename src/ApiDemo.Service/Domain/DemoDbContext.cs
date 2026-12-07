using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 演示数据库上下文
    /// </summary>
    public class DemoDbContext : DbContext
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public DemoDbContext(DbContextOptions<DemoDbContext> options)
            : base(options)
        {
        }

        public DemoDbContext(
            DbContextOptions<DemoDbContext> options,
            IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        ///
        public DbSet<Customer> Customer { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Extend)
                .HasColumnName("Extend")
                .HasColumnType("json")
                .HasConversion(
                    new ValueConverter<CustomerExtend, string>(
                        value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                        value => JsonSerializer.Deserialize<CustomerExtend>(value, (JsonSerializerOptions?)null) ?? new CustomerExtend()));

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditInformation();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        //应用审计信息
        private void ApplyAuditInformation()
        {
            var now = DateTime.UtcNow;
            var currentUser = _httpContextAccessor?.HttpContext?.User;
            var userName = currentUser?.Identity?.Name
                ?? currentUser?.FindFirst("sub")?.Value
                ?? currentUser?.FindFirst("name")?.Value
                ?? "System";

            foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = userName;
                }
                else if (entry.State == EntityState.Modified
                    || entry.State == EntityState.Deleted)
                {
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userName;

                    if (entry.State == EntityState.Modified)
                    {
                        entry.Property(a => a.CreatedAt).IsModified = false;
                        entry.Property(a => a.CreatedBy).IsModified = false;
                    }
                }
            }
        }
    }
}
