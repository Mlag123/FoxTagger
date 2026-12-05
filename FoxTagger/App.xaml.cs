using System.Configuration;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using FoxTagger.Logic;
using FoxTagger.Service;
using Microsoft.Extensions.DependencyInjection;

namespace FoxTagger;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; private set; }

    [DllImport("kernel32.dll")]
    static extern bool AllocConsole();

    protected override void OnStartup(StartupEventArgs e)
    {
        if (e.Args.Length > 0 && string.Equals(e.Args[0], "console"))
            AllocConsole();

#if DEBUG
        //AllocConsole();

#endif

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            File.WriteAllText("crash.log", e.ExceptionObject.ToString());
        };
        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            File.WriteAllText("task_crash.log", e.Exception.ToString());
            e.SetObserved();
        };
        Dispatcher.UnhandledException += (s, e) =>
        {
            File.WriteAllText("ui_crash.log", e.Exception.ToString());
            e.Handled = true;
        };


        base.OnStartup(e);

        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<WindowService>();
        serviceCollection.AddSingleton<ImageEditorService>();
        serviceCollection.AddSingleton<MainViewModel>();
        serviceCollection.AddSingleton<PawsRenderingService>();
        serviceCollection.AddSingleton<CroppingService>();
        serviceCollection.AddSingleton<ImageSaver>();
        ServiceProvider = serviceCollection.BuildServiceProvider();

        var mainWindow = new MainWindow
        {
            DataContext = ServiceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }
}