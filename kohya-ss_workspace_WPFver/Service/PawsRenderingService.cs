using System.Collections.ObjectModel;
using System.Windows;
using kohya_ss_workspace_WPFver.Logic;

namespace kohya_ss_workspace_WPFver.Service;

public class PawsRenderingService
{
 
    
    private readonly Random _rnd = new();
    private TimeSpan _lastRenderTime = TimeSpan.Zero;

    public ObservableCollection<PawItem> Paws { get; } = new();

    public PawsRenderingService(int count = 300)
    {
        GeneratePaws(count);
    }
    
    public void ExplodePaws(double width, double height)
    {
        var rnd = new Random();
        foreach (var paw in Paws)
        {
            paw.VelocityX += (rnd.NextDouble() - 0.5) * 1500;
            paw.VelocityY += (rnd.NextDouble() - 0.5) * 1500;


            paw.HomeX = rnd.Next(0, (int)width);
            paw.HomeY = rnd.Next(0, (int)height);
        }
    }

    private void GeneratePaws(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var x = _rnd.Next(0, 1200);
            var y = _rnd.Next(0, 800);
            Paws.Add(new PawItem
            {
                X = _rnd.Next(0, 1200),
                Y = _rnd.Next(0, 800),
                HomeX = x,
                HomeY = y,
                Rotation = _rnd.Next(0, 360),
                Scale = 0.5 + _rnd.NextDouble() * 0.5,
                Color = "#11FFFFFF",
                RotationSpeed = (_rnd.NextDouble() - 0.5) * 20
            });
        }
    }
    
     public void UpdatePaws(TimeSpan renderTime, Point mousePosition, double width, double height)
    {
        if (_lastRenderTime == TimeSpan.Zero)
        {
            _lastRenderTime = renderTime;
            return;
        }

        double deltaTime = (renderTime - _lastRenderTime).TotalSeconds;
        _lastRenderTime = renderTime;

        if (deltaTime <= 0 || deltaTime > 0.1) return;

        foreach (var paw in Paws)
        {
            paw.Rotation += paw.RotationSpeed * deltaTime;

            double dxMouse = paw.X - mousePosition.X;
            double dyMouse = paw.Y - mousePosition.Y;
            double distMouse = Math.Sqrt(dxMouse * dxMouse + dyMouse * dyMouse);

            if (distMouse < 150 && distMouse > 0)
            {
                paw.Color = "#FFFF6D00"; // Оранжевый
                double force = (150 - distMouse) / 150.0;
                paw.VelocityX += (dxMouse / distMouse) * force * 800 * deltaTime;
                paw.VelocityY += (dyMouse / distMouse) * force * 800 * deltaTime;
            }
            else
            {
                paw.Color = "#11FFFFFF";
            }

            double dxHome = paw.HomeX - paw.X;
            double dyHome = paw.HomeY - paw.Y;
            double springStrength = 2.0;
            paw.VelocityX += dxHome * springStrength * deltaTime;
            paw.VelocityY += dyHome * springStrength * deltaTime;

            paw.X += paw.VelocityX * deltaTime;
            paw.Y += paw.VelocityY * deltaTime;

            paw.VelocityX *= 0.9;
            paw.VelocityY *= 0.9;


            if (paw.X < 0)
            {
                paw.X = 0;
                paw.VelocityX *= -0.8;
            }
            else if (paw.X > width)
            {
                paw.X = width;
                paw.VelocityX *= -0.8;
            }

            if (paw.Y < 0)
            {
                paw.Y = 0;
                paw.VelocityY *= -0.8;
            }
            else if (paw.Y > height)
            {
                paw.Y = height;
                paw.VelocityY *= -0.8;
            }
        }
    }
    
}