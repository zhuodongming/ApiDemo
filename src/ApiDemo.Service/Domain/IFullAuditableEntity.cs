namespace ApiDemo.Service.Domain
{
    /// <summary>
    /// 包含创建、修改和删除审计字段的实体。
    /// </summary>
    /// <typeparam name="TUserId">创建人、修改人、删除人用户Id的类型</typeparam>
    public interface IFullAuditableEntity<TUserId> : IAuditableEntity<TUserId>
    {
        /// <summary>
        /// 是否已删除
        /// </summary>
        bool IsDeleted { get; set; }

        /// <summary>
        /// 删除时间
        /// </summary>
        DateTime? DeletionTime { get; set; }

        /// <summary>
        /// 删除人用户Id
        /// </summary>
        TUserId? DeleterUserId { get; set; }

        /// <summary>
        /// 删除人用户名
        /// </summary>
        string? DeleterUserName { get; set; }
    }
}
