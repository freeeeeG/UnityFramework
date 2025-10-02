using UnityEngine;
using UnityFramework.Core;
using UnityFramework.Core.Interfaces;

public static class ClassExpansion
{
    public static GameCore GameCore;

    public static void LogType(object obj)
    {
        Debug.Log(obj.GetType().Name);
    }

    public static T GetModule<T>(this object obj)
        where T : class, IGameModule
    {
        if (GameCore == null)
        {
            GameCore = GameObject.FindObjectOfType<GameCore>();
        }
        return GameCore.ModuleManager.GetModule<T>();
    }
}
