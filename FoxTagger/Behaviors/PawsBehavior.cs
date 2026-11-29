using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using kohya_ss_workspace_WPFver.Service;
using Microsoft.Xaml.Behaviors;

namespace kohya_ss_workspace_WPFver.Behaviors;

public class PawsBehavior : Behavior<FrameworkElement>
{
    public static readonly DependencyProperty PawsServiceProperty =
        DependencyProperty.Register(nameof(PawsService), typeof(PawsRenderingService), typeof(PawsBehavior));

    public PawsRenderingService? PawsService
    {
        get => (PawsRenderingService?)GetValue(PawsServiceProperty);
        set => SetValue(PawsServiceProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.SizeChanged += OnSizeChanged;
        CompositionTarget.Rendering += OnRendering;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.SizeChanged -= OnSizeChanged;
        CompositionTarget.Rendering -= OnRendering;
        base.OnDetaching();
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        PawsService?.ExplodePaws(e.NewSize.Width, e.NewSize.Height);
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        if (e is RenderingEventArgs args && PawsService != null)
        {
            var mousePos = Mouse.GetPosition(AssociatedObject);
            PawsService.UpdatePaws(args.RenderingTime, mousePos, AssociatedObject.ActualWidth, AssociatedObject.ActualHeight);
        }
    }
}