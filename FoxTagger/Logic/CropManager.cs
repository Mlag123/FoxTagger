using System.Windows;
using System.Windows.Media.Imaging;

namespace FoxTagger.Logic;

public class CropManager
{
    //Deprecated
    public BitmapSource CropImage(int x, int y, int w, int h, BitmapSource source)
    {
        return new CroppedBitmap(source, new Int32Rect(x, y, w, h));
    }
}