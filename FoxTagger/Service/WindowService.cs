using System.Diagnostics;

namespace FoxTagger.Service;

public class WindowService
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