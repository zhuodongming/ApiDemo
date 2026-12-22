using ApiDemo.Service.Domain;
using FreeSql.Aop;
using System.Reflection;

namespace ApiDemo.Service
{
    /// <summary>
    /// 审计字段自动填值：新增时写入创建信息，修改时写入最后修改信息，软删除时写入删除信息
    /// </summary>
    public class AuditFieldsHandler
    {
        /// <summary>
        /// 无登录上下文时使用的默认用户Id
        /// </summary>
        private const long DefaultUserId = 0;

        /// <summary>
        /// 无登录上下文时使用的默认用户名
        /// </summary>
        private const string DefaultUserName = "system";

        /// <summary>
        /// FreeSql 新增/修改自动值处理（挂载到 IFreeSql.Aop.AuditValue）
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">审计事件参数</param>
        public void AuditValue(object? sender, AuditValueEventArgs e)
        {
            var userId = CurrentUserId();
            var userName = CurrentUserName();
            var now = Now();

            switch (e.AuditValueType)
            {
                // 创建时只设置创建审计字段
                case AuditValueType.Insert:
                    switch (e.Property.Name)
                    {
                        case nameof(AuditableEntity.CreationTime):
                            if (IsEmpty(e.Value))
                                e.Value = now;
                            break;

                        case nameof(AuditableEntity.CreatorUserId):
                            if (IsEmpty(e.Value))
                                e.Value = userId;
                            break;

                        case nameof(AuditableEntity.CreatorUserName):
                            if (IsEmpty(e.Value))
                                e.Value = userName;
                            break;

                        default:
                            return;
                    }
                    break;

                // 更新时只设置更新审计字段
                case AuditValueType.Update:
                    switch (e.Property.Name)
                    {
                        case nameof(AuditableEntity.LastModificationTime):
                            e.Value = now;
                            break;

                        case nameof(AuditableEntity.LastModifierUserId):
                            e.Value = userId;
                            break;

                        case nameof(AuditableEntity.LastModifierUserName):
                            e.Value = userName;
                            break;

                        default:
                            return;
                    }
                    break;

                // 插入或更新（InsertOrUpdate / OnDuplicateKeyUpdate 等，触发时无法预知最终是插入还是更新）：
                // 创建字段空值才填（走更新时实体已有值不会覆盖），修改字段始终填（幂等，重复触发无副作用）
                case AuditValueType.InsertOrUpdate:
                    switch (e.Property.Name)
                    {
                        case nameof(AuditableEntity.CreationTime):
                            if (IsEmpty(e.Value))
                                e.Value = now;
                            break;

                        case nameof(AuditableEntity.CreatorUserId):
                            if (IsEmpty(e.Value))
                                e.Value = userId;
                            break;

                        case nameof(AuditableEntity.CreatorUserName):
                            if (IsEmpty(e.Value))
                                e.Value = userName;
                            break;

                        case nameof(AuditableEntity.LastModificationTime):
                            e.Value = now;
                            break;

                        case nameof(AuditableEntity.LastModifierUserId):
                            e.Value = userId;
                            break;

                        case nameof(AuditableEntity.LastModifierUserName):
                            e.Value = userName;
                            break;

                        default:
                            return;
                    }
                    break;

                default:
                    return;
            }

            // 每个实体只处理一次，避免同一实体多列重复赋值
            //e.ObjectAuditBreak = true;
        }

        /// <summary>
        /// 判断属性值是否为空（未赋值）
        /// </summary>
        private static bool IsEmpty(object? value)
        {
            return value == null
                || (value is string str && string.IsNullOrWhiteSpace(str))
                || (value is DateTime dateTime && dateTime == default);
        }

        private static DateTime Now() => DateTime.Now;

        /// <summary>
        /// 当前登录用户Id（无登录上下文时返回默认值）
        /// </summary>
        internal static long CurrentUserId()
        {
            // TODO: 接入登录上下文后，返回当前登录用户的Id
            return DefaultUserId;
        }

        /// <summary>
        /// 当前登录用户名（无登录上下文时返回默认值）
        /// </summary>
        internal static string CurrentUserName()
        {
            // TODO: 接入登录上下文后，返回当前登录用户的用户名
            return DefaultUserName;
        }
    }
}
