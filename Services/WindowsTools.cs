using Microsoft.Win32;
using PortManager.Models;

namespace PortManager.Services;

internal static class WindowsTools
{
    internal static string WindowsDirectory
    {
        get
        {
            var root = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (OperatingSystem.IsWindows() && !Path.IsPathFullyQualified(root))
                throw new DirectoryNotFoundException("Cannot locate the Windows directory.");
            return root;
        }
    }

    // Sysnative bypasses WOW64 redirection only for the calling 32-bit process.
    private static string NativeDirectory => Path.Combine(WindowsDirectory,
        Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess ? "Sysnative" : "System32");
    internal static string PowerShell => Path.Combine(NativeDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
    internal static string Wsl => Path.Combine(NativeDirectory, "wsl.exe");
    internal static string Netsh => Path.Combine(NativeDirectory, "netsh.exe");

    internal static string ResolveCommand(string name) => name switch
    {
        "netsh.exe" => Netsh,
        "schtasks.exe" => Path.Combine(NativeDirectory, "schtasks.exe"),
        "usbipd.exe" => Usbipd(),
        _ => throw new ArgumentException("Unknown Windows command.", nameof(name))
    };

    private static string Usbipd()
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
        using var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var key = machine.OpenSubKey(@"SOFTWARE\usbipd-win");
        if (key?.GetValue("APPLICATIONFOLDER") is string folder && Path.IsPathFullyQualified(folder))
            return Path.Combine(folder, "usbipd.exe");
        throw new WslOperationException("Install usbipd-win before managing USB devices.");
    }

    internal static string VsCode()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        foreach (var root in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                     Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                     Path.Combine(local, "Programs") })
        {
            if (!Path.IsPathFullyQualified(root)) continue;
            var path = Path.Combine(root, "Microsoft VS Code", "Code.exe");
            if (File.Exists(path)) return path;
        }
        throw new WslOperationException("Could not locate Microsoft VS Code in its installation folders.");
    }
}
