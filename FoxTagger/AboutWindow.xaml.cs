using System.Windows;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls;

namespace FoxTagger;

public partial class AboutWindow : MetroWindow
{
    public string Version => "v.1.0.4.3 Unstable" ;

    public AboutWindow()
    {
        InitializeComponent();
        DataContext = this;
    }


    [RelayCommand]
    public void CloseButton()
    {
        this.Close();
    }
}