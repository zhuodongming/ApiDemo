namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 包含创建和修改审计字段的实体基类。
    /// </summary>
    /// <typeparam name="TUserId">创建人、修改人用户Id的类型</typeparam>
    public abstract class AuditableEntity<TUserId> : IAuditableEntity<TUserId>
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// 创建人用户Id
        /// </summary>
        public TUserId? CreatorUserId { get; set; }

        /// <summary>
        /// 创建人用户名
        /// </summary>
        public string? CreatorUserName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastModificationTime { get; set; }

        /// <summary>
        /// 最后修改人用户Id
        /// </summary>
        public TUserId? LastModifierUserId { get; set; }

        /// <summary>
        /// 最后修改人用户名
        /// </summary>
        public string? LastModifierUserName { get; set; }
    }

    /// <summary>
    /// 包含创建和修改审计字段的实体基类（用户Id默认为 string）。
    /// </summary>
    public abstract class AuditableEntity : AuditableEntity<string>, IAuditableEntity
    {
    }
}
