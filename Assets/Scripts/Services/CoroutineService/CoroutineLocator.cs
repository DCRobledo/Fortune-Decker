using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineLocator
{
    private static ICoroutineService m_CoroutineService;

    public static ICoroutineService GetCoroutineService()
    {
        return m_CoroutineService;
    }

    public static void SetCoroutineService(ICoroutineService coroutineService)
    {
        m_CoroutineService = coroutineService; 
    }
}
