using System.Diagnostics;

namespace FoxTagger.Service;

public class WindowService
{
    public void OpenAboutWindow()
    {
        new AboutWindow().ShowDialog();
    }

    public void OpenSettings()
    {
        new Settings().ShowDialog();
    }
    public void OpenGithub()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/Mlag123/FoxTagger.git",
            UseShellExecute = true
        });
    }

    public void OpenYoutubeDownloader()
    {
        new YoutubeDownloaderWindow().ShowDialog();
    }
}