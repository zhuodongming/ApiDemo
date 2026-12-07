namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 包含审计字段的实体基类。
    /// </summary>
    public abstract class AuditableEntity : IAuditableEntity
    {
        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
