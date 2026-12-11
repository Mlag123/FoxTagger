using System.Diagnostics;
using System.IO;

namespace FoxTagger.Service;

public class YoutubeDownloader
{
    static  string  ytdlp = Path.Combine(AppContext.BaseDirectory, "Resources","yt-dlp.exe");

    public static  async Task testDownload()
    {

        var startInfo = new ProcessStartInfo(ytdlp)
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
            RedirectStandardError = true
        };
        
        /*startInfo.ArgumentList.Add("--dump-single-json");
        startInfo.ArgumentList.Add("--no-download");*/
        startInfo.ArgumentList.Add("https://www.youtube.com/watch?v=q0S9yrw7_oE");
        var process = Process.Start(startInfo);
        string a = process.StandardOutput.ReadToEnd();
        
        Console.WriteLine(a);
        process.WaitForExit();
    }
    
}