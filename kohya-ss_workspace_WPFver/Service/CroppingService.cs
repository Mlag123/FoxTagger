using System.Drawing;
using System.Windows;
using System.Windows.Media.Imaging;
using kohya_ss_workspace_WPFver.Logic;

namespace kohya_ss_workspace_WPFver.Service;

public class CroppingService
{
    public BitmapSource? CropImage(BitmapSource currentImage, Rect rect, double canvasWidth, double canvasHeight)
    {
        
        if (currentImage == null || canvasWidth <= 0 || canvasHeight <= 0) return null;

        double imageWidth = currentImage.PixelWidth;
        double imageHeight = currentImage.PixelHeight;

        double scale = Math.Min(canvasWidth / imageWidth, canvasHeight / imageHeight);
        double renderingWidth = imageWidth * scale;
        double renderingHeight = imageHeight * scale;

        double offsetX = (canvasWidth - renderingWidth) / 2.0;
        double offsetY = (canvasHeight - renderingHeight) / 2.0;

        double imageX = (rect.X - offsetX) / scale;
        double imageY = (rect.Y - offsetY) / scale;
        double imageW = rect.Width / scale;
        double imageH = rect.Height / scale;

        int x = (int)Math.Max(0, Math.Min(imageX, imageWidth - 1));
        int y = (int)Math.Max(0, Math.Min(imageY, imageHeight - 1));
        int w = (int)Math.Max(1, Math.Min(imageWidth - x, imageW));
        int h = (int)Math.Max(1, Math.Min(imageHeight - y, imageH));

        var cropped = new CroppedBitmap(currentImage, new Int32Rect(x, y, w, h));
        if (cropped.CanFreeze) cropped.Freeze();

        return cropped;
    }
}