using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using Microsoft.Xaml.Behaviors;

namespace kohya_ss_workspace_WPFver.Behaviors;

public class CropBehavior : Behavior<Canvas>
{
    private Point _startPoint;
    private bool _isDragging;
    
    public static readonly DependencyProperty SelectionRectProperty =
        DependencyProperty.Register("SelectionRect", typeof(Rectangle), typeof(CropBehavior));

    public Rectangle? SelectionRect
    {
        get => (Rectangle?)this.GetValue(SelectionRectProperty);
        set => this.SetValue(SelectionRectProperty, value);
    }
    
     public static readonly DependencyProperty CropCompletedCommandProperty =
        DependencyProperty.Register(nameof(CropCompletedCommand), typeof(ICommand), typeof(CropBehavior));

    public ICommand? CropCompletedCommand
    {
        get => (ICommand?)GetValue(CropCompletedCommandProperty);
        set => SetValue(CropCompletedCommandProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.MouseLeftButtonDown += OnMouseDown;
        AssociatedObject.MouseMove += OnMouseMove;
        AssociatedObject.MouseLeftButtonUp += OnMouseUp;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.MouseLeftButtonDown -= OnMouseDown;
        AssociatedObject.MouseMove -= OnMouseMove;
        AssociatedObject.MouseLeftButtonUp -= OnMouseUp;
        base.OnDetaching();
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (SelectionRect == null) return;

        _isDragging = true;
        _startPoint = e.GetPosition(AssociatedObject);

        // Захватываем мышь, чтобы не потерять событие отпускания за пределами Canvas
        AssociatedObject.CaptureMouse();

        Canvas.SetLeft(SelectionRect, _startPoint.X);
        Canvas.SetTop(SelectionRect, _startPoint.Y);
        SelectionRect.Width = 0;
        SelectionRect.Height = 0;
        SelectionRect.Visibility = Visibility.Visible;
    }

    // 2. ДВИЖЕНИЕ С ЗАЖАТОЙ КНОПКОЙ
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging || SelectionRect == null) return;

        var currentPos = e.GetPosition(AssociatedObject);

        // Math.Min позволяет тянуть рамку в любую сторону (даже влево и вверх)
        double x = Math.Min(currentPos.X, _startPoint.X);
        double y = Math.Min(currentPos.Y, _startPoint.Y);
        double w = Math.Abs(currentPos.X - _startPoint.X);
        double h = Math.Abs(currentPos.Y - _startPoint.Y);

        Canvas.SetLeft(SelectionRect, x);
        Canvas.SetTop(SelectionRect, y);
        SelectionRect.Width = w;
        SelectionRect.Height = h;
    }

    // 3. КНОПКА ОТПУЩЕНА
    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging || SelectionRect == null) return;

        _isDragging = false;
        AssociatedObject.ReleaseMouseCapture();

        var cropRect = new Rect(
            Canvas.GetLeft(SelectionRect),
            Canvas.GetTop(SelectionRect),
            SelectionRect.Width,
            SelectionRect.Height
        );
        SelectionRect.Visibility = Visibility.Collapsed;

        if (cropRect.Width > 5 && cropRect.Height > 5)
        {
            // Упаковываем и саму рамку, и актуальные размеры Canvas
            var result = new CropResult(cropRect, AssociatedObject.ActualWidth, AssociatedObject.ActualHeight);
            CropCompletedCommand?.Execute(result);
        }
    }
    public record CropResult(Rect Selection, double CanvasWidth, double CanvasHeight);

}