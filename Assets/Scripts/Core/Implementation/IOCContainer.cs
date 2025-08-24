using System;
using System.Collections.Generic;
using UnityFramework.Core.Interfaces;

namespace UnityFramework.Core.Implementation
{
    /// <summary>
    /// IOC容器实现
    /// </summary>
    public class IOCContainer : IIOCContainer
    {
        private readonly Dictionary<Type, object> _singletons = new Dictionary<Type, object>();
        private readonly Dictionary<Type, Func<object>> _factories =
            new Dictionary<Type, Func<object>>();
        private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();

        public void Register<T>(T instance)
            where T : class
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            _instances[typeof(T)] = instance;
        }

        public void RegisterSingleton<T>(T instance)
            where T : class
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            _singletons[typeof(T)] = instance;
        }

        public void RegisterFactory<T>(Func<T> factory)
            where T : class
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _factories[typeof(T)] = () => factory();
        }

        public T Resolve<T>()
            where T : class
        {
            var type = typeof(T);

            // 检查单例
            if (_singletons.TryGetValue(type, out var singleton))
                return (T)singleton;

            // 检查实例
            if (_instances.TryGetValue(type, out var instance))
                return (T)instance;

            // 检查工厂
            if (_factories.TryGetValue(type, out var factory))
                return (T)factory();

            throw new InvalidOperationException($"Service of type {type.Name} is not registered.");
        }

        public bool TryResolve<T>(out T instance)
            where T : class
        {
            try
            {
                instance = Resolve<T>();
                return true;
            }
            catch
            {
                instance = null;
                return false;
            }
        }

        public bool IsRegistered<T>()
            where T : class
        {
            var type = typeof(T);
            return _singletons.ContainsKey(type)
                || _instances.ContainsKey(type)
                || _factories.ContainsKey(type);
        }
    }
}
