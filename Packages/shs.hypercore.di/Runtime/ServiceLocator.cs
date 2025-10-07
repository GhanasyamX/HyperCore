using System;
using System.Collections.Generic;

namespace SHS.HyperCore.DI
{
    //yo, here is the update
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> services = new();

        public static void Register<T>(T instance) where T : class
        {
            services[typeof(T)] = instance;
        }

        public static T Get<T>() where T : class
        {
            services.TryGetValue(typeof(T), out var service);
            return service as T;
        }

        public static object Get(Type type)
        {
            services.TryGetValue(type, out var service);
            return service;
        }

        public static void Clear() => services.Clear();
    }
}