namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 包含创建、修改和删除审计字段的实体基类。
    /// </summary>
    /// <typeparam name="TUserId">创建人、修改人、删除人用户Id的类型</typeparam>
    public abstract class FullAuditableEntity<TUserId> : AuditableEntity<TUserId>, IFullAuditableEntity<TUserId>
    {
        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// 删除时间
        /// </summary>
        public DateTime? DeletionTime { get; set; }

        /// <summary>
        /// 删除人用户Id
        /// </summary>
        public TUserId? DeleterUserId { get; set; }

        /// <summary>
        /// 删除人用户名
        /// </summary>
        public string? DeleterUserName { get; set; }
    }

    /// <summary>
    /// 包含创建、修改和删除审计字段的实体基类（用户Id默认为 string）。
    /// </summary>
    public abstract class FullAuditableEntity : FullAuditableEntity<long?>
    {
    }
}
