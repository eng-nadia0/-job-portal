using System;

namespace JobApplicationTracker.Services;

public static class EventHandler
{
    public static void SafeRaise<T>(EventHandler<T>? handler, object? sender, T e)
    {
        if (handler == null)
            return;

        foreach (Delegate av in handler.GetInvocationList())
        {

            try
            {
                ((EventHandler<T>)av)(sender, e);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Handler failed: {ex.Message}");
            }
        }
    }
}
