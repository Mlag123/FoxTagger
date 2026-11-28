using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using kohya_ss_workspace_WPFver.Logic;

namespace kohya_ss_workspace_WPFver.Service;

public class ImageEditorService
{
    private FrameExtractor _frameExtractor = new FrameExtractor();

    private string _videoPath;

    public ImageEditorService()
    {
    }

    public double LoadVideo(string path)
    {
        _frameExtractor.LoadVideo(path);
        return _frameExtractor.getDuration();
    }

    public BitmapSource? GetFrameFromSeconds(double seconds)
    {
        return _frameExtractor.GetFrameAsBitmapSource(seconds);
    }

    public void CroppingImage()
    {
    }

    public ImageWork? SaveFrameFromVideo(double seconds, string prompt)
    {
        var frame = _frameExtractor.GetFrameAsBitmapSource(seconds);
        var _imageWork = new ImageWork()
        {
            IsImages = false,
            IsCropped = false,
            Original = frame,
            Seconds = seconds,
            PromptText = prompt
        };
        return _imageWork;
    }


    public async Task<ObservableCollection<ImageWork>> getAllImagesFromPath(string path)
    {
        string[] paths = Directory.GetFiles(path, "*.png", SearchOption.AllDirectories);
        ObservableCollection<ImageWork> imageWorks = new ObservableCollection<ImageWork>();
        ImageWork imageWork;
        BitmapSource bitmapSource;
        foreach (string p in paths)
        {
            bitmapSource = new  BitmapImage(new Uri(p));
            imageWork = new ImageWork()
            {
                IsCropped = false,
                Original = bitmapSource,
                IsImages = true,
                SourceFileImageName =  Path.GetFileName(p)
            };
            imageWorks.Add(imageWork);
        }
        
        return imageWorks;
    }
}