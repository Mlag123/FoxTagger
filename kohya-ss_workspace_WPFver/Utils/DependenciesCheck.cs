using System;
using System.ComponentModel;
using System.Diagnostics;

namespace kohya_ss_workspace_WPFver.Utils;

public static class DependenciesCheck
{
    public static bool IsGitInstalled(out string version)
    {
        version = string.Empty;

        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            Arguments = "--version",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process == null) return false;

            version = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();

            return process.ExitCode == 0;
        }
        catch (Win32Exception)
        {
            return false;
        }
    }
}