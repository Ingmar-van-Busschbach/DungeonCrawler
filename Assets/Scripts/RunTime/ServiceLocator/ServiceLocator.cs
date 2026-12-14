using System.Collections.Generic;
using System;
public class ServiceLocator
{
    private static Dictionary<Type, object> services = new Dictionary<Type, object>();

    public static void RegisterService<T>(T service)
    {
        if (!services.ContainsKey(typeof(T)))
        {
            services[typeof(T)] = service;
        }
        else
        {
            throw new Exception("Service type: " + typeof(T).ToString() +
                " was already registered, unregister it first.");
        }
    }

    public static void UnregisterService<T>(T service)
    {
        if (services.ContainsKey(typeof(T)))
        {
            services.Remove(typeof(T));
        }
    }

    public static T GetService<T>()
    {
        try
        {
            return (T)services[typeof(T)];
        }
        catch
        {
            throw new Exception("Service type: " + typeof(T).ToString() +
                " not found, register it first");
        }
    }
}