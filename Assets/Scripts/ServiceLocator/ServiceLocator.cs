using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceLocator
{
    public static ServiceLocator instance { get { if(m_Instance == null) { m_Instance = new ServiceLocator(); } return m_Instance; } }
    private static ServiceLocator m_Instance;

    private Dictionary<Type, object> services;

    public ServiceLocator()
    {
        services = new Dictionary<Type, object>();
    }

    public void SetService<T>(T service)
    {      
        var type = typeof(T);

        if (!services.ContainsKey(type))
        {
            services.Add(typeof(T), service);
        }
    }

    public T GetService<T>()
    {
        var type = typeof(T);

        if (!services.TryGetValue(type, out var service))
        {
            Debug.LogError($"[ERROR]: Service {type} not found");
        }

        return (T) service;
    }

    public void ClearServices()
    {
        services.Clear();
    }
}
