using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FoxTagger.Ai;
using FoxTagger.Logic;
using FoxTagger.Service;
using FoxTagger.Utils;
using MahApps.Metro.Controls;
using Microsoft.Win32;
using Point = System.Windows.Point;


namespace FoxTagger;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : MetroWindow
{
    public MainWindow()
    {
        RenderOptions.ProcessRenderMode = RenderMode.Default;
        //  new ConfigureService();


        var a = new BitmapImage();
        a.BeginInit();
        a.UriSource = new Uri("./test/фыв.png", UriKind.RelativeOrAbsolute);
        a.CacheOption = BitmapCacheOption.OnLoad;
        a.EndInit();
        a.Freeze();
        Loaded += async (s, e) =>
        {
            var tags = await AiTaggerService.GetPrompt(a);
            Console.WriteLine(string.Join(", ", tags));
        };

        InitializeComponent();


        //test code
        //  DependenciesCheck.IsGitInstalled(out string gitVersion);
    }

    async Task testDownload()
    {
        //YoutubeDownloader.testDownload();
    }
}