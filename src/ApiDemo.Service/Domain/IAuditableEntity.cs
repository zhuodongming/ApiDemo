namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 可审计实体。
    /// </summary>
    public interface IAuditableEntity
    {
        DateTime CreatedAt { get; set; }

        string? CreatedBy { get; set; }

        DateTime? UpdatedAt { get; set; }

        string? UpdatedBy { get; set; }
    }
}
