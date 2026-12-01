using System.Windows.Input;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace kohya_ss_workspace_WPFver.Logic;

public partial class ImageWork : ObservableObject 
{
    public double Seconds { get; set; }
    public bool IsImage { get; set; }
    public string SourceFileImageName { get; set; }
    public string FilePath { get; set; }

    [ObservableProperty]
    private BitmapSource _original;

    [ObservableProperty]
    private BitmapSource _cropped;

    [ObservableProperty]
    private bool _isCropped;

    [ObservableProperty]
    private string _promptText;

    [ObservableProperty]
    private int _newResizeWidth;

    [ObservableProperty]
    private int _newResizeHeight;
}