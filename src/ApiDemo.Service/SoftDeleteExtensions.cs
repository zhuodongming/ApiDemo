using ApiDemo.Service.Domain;
using FreeSql;
using System.Linq.Expressions;

namespace ApiDemo.Service
{
    /// <summary>
    /// 软删除扩展方法：将删除转为 UPDATE 置 IsDeleted = true，并填写删除、修改审计字段。
    /// 适用于所有继承 FullAuditableEntity 的实体。
    /// </summary>
    public static class SoftDeleteExtensions
    {
        /// <summary>
        /// 软删除（条件删除）：UPDATE ... SET IsDeleted = 1 并填写删除、修改审计字段
        /// </summary>
        /// <typeparam name="TEntity">实体类型，须继承 FullAuditableEntity</typeparam>
        /// <param name="fsql">FreeSql 实例</param>
        /// <param name="exp">删除条件</param>
        /// <returns>影响行数</returns>
        public static Task<int> SoftDeleteAsync<TEntity>(this IFreeSql fsql, Expression<Func<TEntity, bool>> exp)
            where TEntity : FullAuditableEntity
        {
            var (userId, userName, now) = Audit();

            return fsql.Update<TEntity>()
                .Where(exp)
                .Where(a => a.IsDeleted == false)
                .Set(a => a.IsDeleted, true)
                .Set(a => a.DeletionTime, now)
                .Set(a => a.DeleterUserId, userId)
                .Set(a => a.DeleterUserName, userName)
                .Set(a => a.LastModificationTime, now)
                .Set(a => a.LastModifierUserId, userId)
                .Set(a => a.LastModifierUserName, userName)
                .ExecuteAffrowsAsync();
        }

        /// <summary>
        /// 软删除（条件删除）：UPDATE ... SET IsDeleted = 1 并填写删除、修改审计字段
        /// </summary>
        /// <typeparam name="TEntity">实体类型，须继承 FullAuditableEntity</typeparam>
        /// <param name="repository">实体仓储</param>
        /// <param name="exp">删除条件</param>
        /// <returns>影响行数</returns>
        public static Task<int> SoftDeleteAsync<TEntity>(this IBaseRepository<TEntity> repository, Expression<Func<TEntity, bool>> exp)
            where TEntity : FullAuditableEntity
        {
            return repository.Orm.SoftDeleteAsync(exp);
        }

        /// <summary>
        /// 获取当前审计上下文（用户Id、用户名、时间）
        /// </summary>
        /// <returns>用户Id、用户名、当前时间</returns>
        private static (long UserId, string UserName, DateTime Now) Audit()
        {
            return (AuditFieldsHandler.CurrentUserId(), AuditFieldsHandler.CurrentUserName(), DateTime.Now);
        }
    }
}
