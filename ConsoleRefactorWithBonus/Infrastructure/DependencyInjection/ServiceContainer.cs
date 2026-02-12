using System;
using System.Collections.Generic;

namespace ConsoleRefactorWithBonus.Infrastructure.DependencyInjection
{
    /// <summary>
    /// 簡單的依賴注入容器
    /// </summary>
    public class ServiceContainer
    {
        private readonly Dictionary<Type, Func<object>> _services = new Dictionary<Type, Func<object>>();
        private readonly Dictionary<Type, object> _singletons = new Dictionary<Type, object>();

        /// <summary>
        /// 註冊暫時性服務 (每次取得都建立新實例)
        /// </summary>
        public void RegisterTransient<TInterface, TImplementation>()
            where TImplementation : class, TInterface, new()
        {
            _services[typeof(TInterface)] = () => new TImplementation();
        }

        /// <summary>
        /// 註冊暫時性服務 (使用工廠方法)
        /// </summary>
        public void RegisterTransient<TInterface>(Func<TInterface> factory)
        {
            _services[typeof(TInterface)] = () => factory();
        }

        /// <summary>
        /// 註冊單例服務
        /// </summary>
        public void RegisterSingleton<TInterface, TImplementation>()
            where TImplementation : class, TInterface, new()
        {
            _services[typeof(TInterface)] = () =>
            {
                if (!_singletons.ContainsKey(typeof(TInterface)))
                {
                    _singletons[typeof(TInterface)] = new TImplementation();
                }
                return _singletons[typeof(TInterface)];
            };
        }

        /// <summary>
        /// 註冊單例服務 (使用實例)
        /// </summary>
        public void RegisterSingleton<TInterface>(TInterface instance)
        {
            _singletons[typeof(TInterface)] = instance;
            _services[typeof(TInterface)] = () => instance;
        }

        /// <summary>
        /// 解析服務
        /// </summary>
        public TInterface Resolve<TInterface>()
        {
            return (TInterface)Resolve(typeof(TInterface));
        }

        /// <summary>
        /// 解析服務
        /// </summary>
        public object Resolve(Type type)
        {
            if (_services.ContainsKey(type))
            {
                return _services[type]();
            }
            
            throw new InvalidOperationException($"Service of type {type.Name} is not registered.");
        }

        /// <summary>
        /// 檢查服務是否已註冊
        /// </summary>
        public bool IsRegistered<TInterface>()
        {
            return _services.ContainsKey(typeof(TInterface));
        }

        /// <summary>
        /// 檢查服務是否已註冊
        /// </summary>
        public bool IsRegistered(Type type)
        {
            return _services.ContainsKey(type);
        }
    }
}