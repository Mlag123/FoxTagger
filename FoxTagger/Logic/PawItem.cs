using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FoxTagger.Logic;

public partial  class PawItem : ObservableObject
{
    [ObservableProperty] private double x;
    [ObservableProperty] private double y;
    [ObservableProperty] private Color colorFirst;
    [ObservableProperty] private Color colorSecond;
    [ObservableProperty] private double scale = 1.0; 
    [ObservableProperty] private double rotation = 0;
    [ObservableProperty] private double offsetFirst = 1.0;
    [ObservableProperty] private double offsetSecond = 0.0;

    
    
    public double VelocityX { get; set; }
    public double VelocityY { get; set; }
    public double RotationSpeed { get; set; }
    public double HomeX { get; set; }
    public double HomeY { get; set; }
}