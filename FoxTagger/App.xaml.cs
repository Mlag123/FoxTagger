using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using kohya_ss_workspace_WPFver.Logic;
using kohya_ss_workspace_WPFver.Service;
using Microsoft.Extensions.DependencyInjection;

namespace kohya_ss_workspace_WPFver;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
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