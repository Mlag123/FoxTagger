using System.Diagnostics;

namespace kohya_ss_workspace_WPFver.Service;

public class IWindowService
{
    public void OpenAboutWindow()
    {
        new AboutWindow().ShowDialog();
    }

    public void OpenGithub()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/Mlag123/kohya-ss_workspace_WPFver",
            UseShellExecute = true
        });
    }
}