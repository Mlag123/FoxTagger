using System.Windows;
using kohya_ss_workspace_WPFver.Ai;

namespace kohya_ss_workspace_WPFver;

public partial class AITestWIndow : Window
{
    //test code
    private LLamaLoader _ai;

    public AITestWIndow()
    {
        InitializeComponent();
        _ = InitializeAiAsync();
    }

    private async Task InitializeAiAsync()
    {
        try
        {
            _ai = new LLamaLoader();
            await _ai.InitializeAsync();
            Dispatcher.Invoke(() => Console.WriteLine("AI ready"));
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() => Console.WriteLine($"AI init failed: {ex.Message}"));
        }
    }
    private CancellationTokenSource _aiCts;

    private async void ButtonBase_OnClick(object sender, RoutedEventArgs e)
    {
        if (_ai == null)
        {
            Console.WriteLine("AI not ready yet");
            return;
        }

        var input = UserInputBox.Text?.Trim();
        if (string.IsNullOrEmpty(input)) return;

        UserInputBox.Clear();
        AIOUT.Text = "";
        _aiCts?.Cancel();
        _aiCts = new CancellationTokenSource();

        try
        {
            await foreach (var token in _ai.AskAsync(input, _aiCts.Token))
            {
                AIOUT.Text += token; // Dispatcher не нужен — мы уже в UI-потоке
            }
        }
        catch (OperationCanceledException)
        {
            /* отменили */
        }
        catch (Exception ex)
        {
            Console.WriteLine($"AI error: {ex.Message}");
        }
    }
}