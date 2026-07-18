using System;

namespace Xornity.Core
{
    public static class XDebug
    {
        public static void Log(object message)
        {
            Console.WriteLine($"[XDebug] {message}");
        }

        public static void Log(object message, object context)
        {
            Console.WriteLine($"[XDebug] {message} (Context: {context})");
        }

        public static void LogError(object message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[XError] {message}");
            Console.ResetColor();
        }

        public static void LogError(object message, object context)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[XError] {message} (Context: {context})");
            Console.ResetColor();
        }

        public static void LogWarning(object message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[XWarning] {message}");
            Console.ResetColor();
        }

        public static void LogWarning(object message, object context)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[XWarning] {message} (Context: {context})");
            Console.ResetColor();
        }
    }
}