using System;

namespace UnityFramework.Core.Interfaces
{
    /// <summary>
    /// IOC容器接口
    /// </summary>
    public interface IIOCContainer
    {
        /// <summary>
        /// 注册服务（单例模式）
        /// </summary>
        void Register<T>(T instance)
            where T : class;

        /// <summary>
        /// 解析服务
        /// </summary>
        T Resolve<T>()
            where T : class;

        /// <summary>
        /// 尝试解析服务
        /// </summary>
        bool TryResolve<T>(out T instance)
            where T : class;

        /// <summary>
        /// 检查服务是否已注册
        /// </summary>
        bool IsRegistered<T>()
            where T : class;
    }
}
