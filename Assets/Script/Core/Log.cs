using System.Runtime.CompilerServices;
using UnityEngine;

public static class Log
{
    public static void Info(
        Object context,
        string message,
        [CallerMemberName] string methodName = "")
    {
        Write("INFO", context, methodName, message);
    }

    public static void Warning(
        Object context,
        string message,
        [CallerMemberName] string methodName = "")
    {
        Write("WARNING", context, methodName, message);
    }

    public static void Error(
        Object context,
        string message,
        [CallerMemberName] string methodName = "")
    {
        Write("ERROR", context, methodName, message);
    }

    public static void Ping()
    {
        Debug.LogWarning("!");
    }

    private static void Write(
        string level,
        Object context,
        string methodName,
        string message)
    {
        string className = context != null
            ? context.GetType().Name
            : "Unknown";

        string formattedMessage =
            $"[{level}] [{className}.{methodName}] {message}";

        switch (level)
        {
            case "WARNING":
                Debug.LogWarning(formattedMessage, context);
                break;

            case "ERROR":
                Debug.LogError(formattedMessage, context);
                break;

            default:
                Debug.Log(formattedMessage, context);
                break;
        }
    }
}