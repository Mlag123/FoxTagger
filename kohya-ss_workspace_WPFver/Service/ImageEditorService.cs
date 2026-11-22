using System.Diagnostics;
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

    public ImageWork? SaveFrameFromVideo(double seconds,string prompt)
    {
        
        var frame  = _frameExtractor.GetFrameAsBitmapSource(seconds);
       var _imageWork =  new ImageWork()
        {
            IsCropped = false,
            Original = frame,
            Seconds = seconds,
            PromptText =  prompt
        };
        return _imageWork;
    }
    
}