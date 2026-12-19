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

                case nameof(FullAuditableEntity.IsDeleted):
                    if (e.Value is false)
                        break;
                    if (e.Value is null or true)
                    {
                        // 软删除：标记删除并补齐删除审计字段
                        e.Value = true;
                        FillDeletionFields(e.Object, userId, userName, now);
                    }
                    break;

                case nameof(FullAuditableEntity.DeletionTime):
                    if (IsDeleted(e.Object) && IsEmpty(e.Value))
                        e.Value = now;
                    break;

                case nameof(FullAuditableEntity.DeleterUserId):
                    if (IsDeleted(e.Object) && IsEmpty(e.Value))
                        e.Value = userId;
                    break;

                case nameof(FullAuditableEntity.DeleterUserName):
                    if (IsDeleted(e.Object) && IsEmpty(e.Value))
                        e.Value = userName;
                    break;

                default:
                    return;
            }

            // 每个实体只处理一次，避免同一实体多列重复赋值
            e.ObjectAuditBreak = true;
        }

        /// <summary>
        /// 填充实体上的删除审计字段
        /// </summary>
        private static void FillDeletionFields(object entity, long userId, string userName, DateTime now)
        {
            var type = entity.GetType();
            SetIfExists(entity, type, nameof(FullAuditableEntity.DeletionTime), now);
            SetIfExists(entity, type, nameof(FullAuditableEntity.DeleterUserId), userId);
            SetIfExists(entity, type, nameof(FullAuditableEntity.DeleterUserName), userName);
        }

        /// <summary>
        /// 判断实体当前是否已标记为删除
        /// </summary>
        private static bool IsDeleted(object entity)
        {
            var property = entity.GetType().GetProperty(nameof(FullAuditableEntity.IsDeleted), BindingFlags.Public | BindingFlags.Instance);
            return property != null && property.GetValue(entity) is true;
        }

        /// <summary>
        /// 给实体属性赋值；属性不存在、只读或类型不匹配时跳过
        /// </summary>
        private static void SetIfExists(object entity, Type type, string propertyName, object? value)
        {
            var property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || property.SetMethod == null || !property.SetMethod.IsPublic)
                return;

            if (value == null ? property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) == null
                : !property.PropertyType.IsInstanceOfType(value))
                return;

            property.SetValue(entity, value);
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

        private static long CurrentUserId()
        {
            // TODO: 接入登录上下文后，返回当前登录用户的Id
            return DefaultUserId;
        }

        private static string CurrentUserName()
        {
            // TODO: 接入登录上下文后，返回当前登录用户的用户名
            return DefaultUserName;
        }
    }
}
