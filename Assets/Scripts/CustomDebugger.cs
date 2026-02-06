using UnityEngine;

public static class CustomDebugger
{
    private static bool isDebugActive = true;
    public static void LogError(object message, GameObject sender = null)
    {
        if (!isDebugActive) return;
        if (sender != null)
            Debug.LogError("Отправитель: " + sender.name + "Сообщение: " + message);
        else
            Debug.LogError(message);
    }
    public static void Log(object message, GameObject sender = null)
    {
        if (!isDebugActive) return;
        if (sender != null)
            Debug.Log("Отправитель: " + sender.name + "Сообщение: " + message);
        else
            Debug.Log(message);
    }
    public static void LogWarning(object message, GameObject sender = null)
    {
        if (!isDebugActive) return;
        if (sender != null)
            Debug.LogWarning("Отправитель: " + sender.name + "Сообщение: " + message);
        else
            Debug.LogWarning(message);
    }
}
