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

        public void Register<T>(T instance)
            where T : class
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            _singletons[typeof(T)] = instance;
        }

        public T Resolve<T>()
            where T : class
        {
            var type = typeof(T);

            if (_singletons.TryGetValue(type, out var singleton))
                return (T)singleton;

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
            return _singletons.ContainsKey(typeof(T));
        }
    }
}
