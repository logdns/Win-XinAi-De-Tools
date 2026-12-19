using System.Diagnostics;
using System.Text;

namespace PortManager.Services;

internal static class PowerShellProcess
{
    // Transport user text as data, including PowerShell's Unicode quote delimiters.
    internal static string StringExpression(string value)
    {
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(value));
        return $"[Text.Encoding]::Unicode.GetString([Convert]::FromBase64String('{encoded}'))";
    }

    internal static ProcessStartInfo CreateStartInfo(string script)
    {
        var info = new ProcessStartInfo
        {
            FileName = WindowsTools.PowerShell,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = new UTF8Encoding(false),
            StandardErrorEncoding = new UTF8Encoding(false)
        };
        foreach (var argument in new[] { "-NoLogo", "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-Command" })
            info.ArgumentList.Add(argument);
        // Windows PowerShell 5.1 otherwise writes using the console's legacy code page.
        info.ArgumentList.Add("[Console]::OutputEncoding=[Text.UTF8Encoding]::new($false); $OutputEncoding=[Console]::OutputEncoding; " + script);
        return info;
    }
}
