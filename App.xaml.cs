using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace TokenExtractor;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
    }

    private static string WriteCrashLog(Exception exception)
    {
        var logText = $"""
            Token Extractor startup/runtime error
            Time: {DateTimeOffset.Now:O}
            {exception}
            {Environment.NewLine}
            """;

        try
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TokenExtractor");

            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, "error.log");
            File.AppendAllText(path, logText, new UTF8Encoding(false));
            return path;
        }
        catch
        {
            var fallback = Path.Combine(Path.GetTempPath(), "TokenExtractor-error.log");
            try
            {
                File.AppendAllText(fallback, logText, new UTF8Encoding(false));
            }
            catch
            {
                // There is no further safe recovery if both locations are unavailable.
            }

            return fallback;
        }
    }

    private void OnDispatcherUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        var logPath = WriteCrashLog(e.Exception);

        MessageBox.Show(
            $"Token Extractor encountered an unexpected error and must close.\n\n" +
            $"An error log was saved here:\n{logPath}\n\n" +
            $"Please send that log to the developer.",
            "Token Extractor - Startup Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
        Shutdown(-1);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            WriteCrashLog(exception);
        }
    }
}
