using System;
using System.IO;

namespace YoutubeNerServer.Services;

public static class Logger
{
    private static readonly object _lock = new();

    public static void Log(string message)
    {
        lock (_lock)
        {
            /*File.AppendAllText(
                "server.log",
                $"{DateTime.Now:O} {message}{Environment.NewLine}"
            );*/
            Console.WriteLine(message);
        }
    }
}