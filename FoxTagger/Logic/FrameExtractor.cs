using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using FFMediaToolkit.Decoding;
using FFMediaToolkit.Graphics;
using SkiaSharp;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SkiaSharp.Views.WPF;

namespace FoxTagger.Logic;

public class FrameExtractor : IDisposable
{
    private string? videoPath = null;

    private MediaFile? mediaFile = null;
    private readonly object _lock = new();
    private double _lastRequestedSeconds;

    private SKBitmap initBitmap(MediaFile file)
    {
        var bitmap = new SKBitmap(
            file.Video.Info.FrameSize.Width,
            file.Video.Info.FrameSize.Height,
            SKColorType.Bgra8888,
            SKAlphaType.Unpremul
        );

        return bitmap;
    }

    public void LoadVideo(string path)
    {
        lock (_lock)
        {
            videoPath = path;

            mediaFile?.Dispose();

            mediaFile = MediaFile.Open(videoPath);
        }
    }


    public Task<BitmapSource?> GetFrameAsBitmapSource(double seconds)
    {
        _lastRequestedSeconds = seconds;
        return Task.Run<BitmapSource?>(() =>
        {
            lock (_lock)
            {
                if (mediaFile == null || Math.Abs(_lastRequestedSeconds - seconds) > 0.001)
                {
                    return null;
                }

                var imageData = mediaFile.Video.GetFrame(TimeSpan.FromSeconds(seconds));
                int width = imageData.ImageSize.Width;
                int height = imageData.ImageSize.Height;

                WriteableBitmap writeableBitmap = new WriteableBitmap(
                    width, height,
                    96, 96,
                    PixelFormats.Bgr24,
                    null);

                writeableBitmap.Lock();

                writeableBitmap.WritePixels(
                    new Int32Rect(0, 0, width, height),
                    imageData.Data.ToArray(),
                    imageData.Stride,
                    0);

                writeableBitmap.Unlock();
                writeableBitmap.Freeze();

                return writeableBitmap;
            }
        });
    }

    public static BitmapImage? LoadBitmap(string? filepath)
    {
        if (string.IsNullOrWhiteSpace(filepath) || !File.Exists(filepath))
        {
            return null;
        }

        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(Path.GetFullPath(filepath), UriKind.Absolute);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    
    public double getDuration()
    {
        lock (_lock)
        {
            if (mediaFile == null) return 0;

            TimeSpan duration = mediaFile.Info.Duration;
            return duration.TotalSeconds;
        }
    }

    public ImageData getFrameFromTimeSpan(double seconds)
    {
        return mediaFile.Video.GetFrame(TimeSpan.FromSeconds(seconds));
    }

    public void Dispose()
    {
        lock (_lock)
        {
            mediaFile.Dispose();
        }
    }
}