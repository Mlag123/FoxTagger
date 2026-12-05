using System.Diagnostics;
using System.Windows;
using MahApps.Metro.Controls;

namespace FoxTagger;

public partial class Settings : MetroWindow
{
    public Settings()
    {
        InitializeComponent();
    }

    private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://youtu.be/q0S9yrw7_oE",
            UseShellExecute = true
        });
    }
}