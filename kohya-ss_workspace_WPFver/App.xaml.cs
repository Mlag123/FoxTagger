using System.Configuration;
using System.Data;
using System.Windows;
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
        base.OnStartup(e);

        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<IWindowService>(); 
        serviceCollection.AddSingleton<ImageEditorService>();
        serviceCollection.AddSingleton<MainViewModel>();
        serviceCollection.AddSingleton<PawsRenderingService>();

        ServiceProvider = serviceCollection.BuildServiceProvider();

        var mainWindow = new MainWindow
        {
            DataContext = ServiceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }
}