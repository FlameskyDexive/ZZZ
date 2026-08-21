using UnityEngine;

namespace MagicaCloth2
{
    /// <summary>
    /// Unity 6000.4+ 将 Object.GetInstanceID() 标记为过时错误（CS0619），
    /// 统一改用 GetEntityId/EntityId 路径获取对象标识。
    /// 原代码中所有 xxx.GetInstanceID() 调用统一替换为 MagicaObjectID.Get(xxx)，
    /// 低版本 Unity 仍走 GetInstanceID 以保持兼容。
    /// </summary>
    public static class MagicaObjectID
    {
        /// <summary>
        /// 获取对象标识；对象为空时返回 0。
        /// </summary>
        public static int Get(Object obj)
        {
            if (obj == null)
            {
                return 0;
            }

#if UNITY_6000_4_OR_NEWER
            // EntityId 转 ulong 再截断为 int，作为会话内的唯一键使用
            return (int)EntityId.ToULong(obj.GetEntityId());
#else
#pragma warning disable CS0618 // 低版本 Unity 中 GetInstanceID 仅为过时警告，此处是兼容层唯一入口
            return obj.GetInstanceID();
#endif
            return 0;
        }

        /// <summary>
        /// 获取对象标识；对象为空时返回指定的 nullValue。
        /// </summary>
        public static int Get(Object obj, int nullValue)
        {
            return obj == null ? nullValue : Get(obj);
        }
    }
}
