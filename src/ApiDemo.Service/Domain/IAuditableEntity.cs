namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 可审计实体。
    /// </summary>
    /// <typeparam name="TUserId">创建人、修改人用户Id的类型</typeparam>
    public interface IAuditableEntity<TUserId>
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        DateTime CreationTime { get; set; }

        /// <summary>
        /// 创建人用户Id
        /// </summary>
        TUserId? CreatorUserId { get; set; }

        /// <summary>
        /// 创建人用户名
        /// </summary>
        string? CreatorUserName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        DateTime? LastModificationTime { get; set; }

        /// <summary>
        /// 最后修改人用户Id
        /// </summary>
        TUserId? LastModifierUserId { get; set; }

        /// <summary>
        /// 最后修改人用户名
        /// </summary>
        string? LastModifierUserName { get; set; }
    }

    /// <summary>
    /// 可审计实体（用户Id默认为 string）。
    /// </summary>
    public interface IAuditableEntity : IAuditableEntity<string>
    {
    }
}
