using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using FoxTagger.Logic;


namespace FoxTagger.Service;

public class ImageEditorService
{
    private FrameExtractor _frameExtractor = new FrameExtractor();

    private string _videoPath;

   public static string[] supportedExtensions =
    {
        ".png", ".jpg", ".jpeg", ".bmp",
        ".gif", ".tif", ".tiff",
        ".webp"
    };

    public ImageEditorService()
    {
    }

    public double LoadVideo(string path)
    {
        _frameExtractor.LoadVideo(path);
        return _frameExtractor.getDuration();
    }

    public async Task<BitmapSource?> GetFrameFromSeconds(double seconds)
    {
        var frame = await _frameExtractor.GetFrameAsBitmapSource(seconds);
        return frame;
    }

    public void CroppingImage()
    {
    }

    public async Task<ImageWork?> SaveFrameFromVideo(double seconds, string prompt)
    {
        var frame = await _frameExtractor.GetFrameAsBitmapSource(seconds);
        var _imageWork = new ImageWork()
        {
            IsImage = false,
            IsCropped = false,
            Original = frame,
            Seconds = seconds,
            PromptText = prompt
        };
        return _imageWork;
    }


    public async Task<ImageWork?> getImageFromPath(string path)
    {
        BitmapImage BitmapImage = new();
        BitmapImage.BeginInit();
        BitmapImage.CacheOption = BitmapCacheOption.OnLoad;
        BitmapImage.UriSource = new Uri(path);
        BitmapImage.EndInit();
        BitmapImage.Freeze();

        var imageWork = new ImageWork()
        {
            SourceFileImageName = path, //todo it maybe caused bug!
            IsImage = true,
            IsCropped = false,
            Original = BitmapImage
        };
        return imageWork;
    }
    
    public async Task<ObservableCollection<ImageWork>> getAllImagesFromPath(string path)
    {
        string[] paths = Directory
            .GetFiles(path, "*.*", SearchOption.AllDirectories)
            .Where(file => supportedExtensions.Contains(
                Path.GetExtension(file),
                StringComparer.OrdinalIgnoreCase))
            .ToArray();
        ObservableCollection<ImageWork> imageWorks = new ObservableCollection<ImageWork>();
        ImageWork imageWork;
        
        foreach (string p in paths)
        {

            BitmapImage BitmapImage = new();
            BitmapImage.BeginInit();
            BitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            BitmapImage.UriSource = new Uri(p);
            BitmapImage.EndInit();
            BitmapImage.Freeze();
            imageWork = new ImageWork()
            {
                IsCropped = false,
                Original = BitmapImage,
                IsImage = true,
                SourceFileImageName = Path.GetFileName(p)
            };
            imageWorks.Add(imageWork);
        }

        return imageWorks;
    }

    public void Dispose()
    {
        _frameExtractor.Dispose();
    }
}