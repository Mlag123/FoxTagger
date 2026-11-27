using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using kohya_ss_workspace_WPFver.Behaviors;
using kohya_ss_workspace_WPFver.Logic;
using kohya_ss_workspace_WPFver.Service;
using Microsoft.Win32;
using Image = System.Windows.Controls.Image;

namespace kohya_ss_workspace_WPFver;

public partial class MainViewModel : ObservableObject
{
    private readonly IWindowService _windowService;

    private readonly ImageEditorService _imageEditorService;

    //private readonly PawsRenderingService _pawsService = new();
    private readonly CroppingService _croppingService = new();
    public PawsRenderingService PawsService { get; }

    public CropBehavior SelectionRect { get; } = new();


    public MainViewModel(IWindowService windowService, ImageEditorService imageEditorService,
        PawsRenderingService pawsRenderingService)
    {
        _windowService = windowService;
        _imageEditorService = imageEditorService;
        PawsService = pawsRenderingService;
    }


    [ObservableProperty] private string _prompt;

    [ObservableProperty] private string resolutionWidth;

    [ObservableProperty] private string resolutionHeight;

    [ObservableProperty] private BitmapSource imageOriginal;

    public ObservableCollection<ImageWork> CroppedImages { get; } = new();
    [ObservableProperty] private string imageName;
    [ObservableProperty] private string consoleLog = string.Empty;
    [ObservableProperty] private string videoTimelineText = "00:00    res:0:0";

    [ObservableProperty] private int progressValue;
    [ObservableProperty] private int progressMax;
    [ObservableProperty] private bool isGenerating;

    //new
    [ObservableProperty] private double _currentSeconds;
    [ObservableProperty] private double _videoDuration;
    [ObservableProperty] private ImageWork? _selectedImage;

    private ImageWork currentWork;

    //[ObservableProperty] private string _currentPrompt; 

    private String imagePathSource;


    private string currentVersion = "1.0.4.* EXPERIMENTAL";


    public string OutputPath { get; set; }

    public string FolderToSource { get; set; }


    public MainViewModel()
    {
    }


    partial void OnCurrentSecondsChanged(double value)
    {
        if (VideoDuration <= 0) return;

        var frame = _imageEditorService.GetFrameFromSeconds(value);
        if (frame != null)
        {
            ImageOriginal = frame;
            UpdateTimeline(value, frame);
        }
    }


    [RelayCommand]
    private void CropCompleted(CropBehavior.CropResult cropData)
    {
        if (ImageOriginal == null) return;

        var croppedImage = _croppingService.CropImage(
            ImageOriginal,
            cropData.Selection,
            cropData.CanvasWidth,
            cropData.CanvasHeight
        );

        var croppedImageWork = new ImageWork()
        {
            Original = ImageOriginal,
            Cropped = croppedImage,
            PromptText = Prompt ?? string.Empty,
            IsCropped = true,
            Seconds = VideoDuration > 0 ? CurrentSeconds : -1
        };
        ImageOriginal = croppedImage;
        CroppedImages.Add(croppedImageWork);
    }

    public void UpdateTimeline(double seconds, BitmapSource image)
    {
        if (image == null) return;

        int minutes = (int)seconds / 60;
        int secs = (int)seconds % 60;
        int w = (int)image.Width;
        int h = (int)image.Height;

        VideoTimelineText = $"{minutes}:{secs}    res:{w}:{h}";
    }


    [RelayCommand]
    private void ClickAbout()
    {
        _windowService.OpenAboutWindow();
    }

    [RelayCommand]
    private void GitHubAction()
    {
        _windowService.OpenGithub();
    }

    [RelayCommand]
    private async Task FolderPicker()
    {
        OpenFolderDialog dialog = new OpenFolderDialog
        {
            Title = "Choose folder",
            Multiselect = false
        };
        if (dialog.ShowDialog() == true)
        {
            imagePathSource = dialog.FolderName;

            CroppedImages.Clear();
            var images = await _imageEditorService.getAllImagesFromPath(imagePathSource);
            foreach (var img in images)
            {
                CroppedImages.Add(img);
            }


            DebugText($"Images path {imagePathSource}");
        }
    }

    [RelayCommand]
    private void FilePicker()
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Video files (*.mp4)|*.mp4|All files (*.*)|*.*";
        if (openFileDialog.ShowDialog() == true)
        {
            FolderToSource = openFileDialog.FileName;
            VideoDuration = _imageEditorService.LoadVideo(openFileDialog.FileName);
            CurrentSeconds = 0;
            ImageOriginal = _imageEditorService.GetFrameFromSeconds(0);
            UpdateTimeline(0, ImageOriginal);
            DebugText($"Loaded: {openFileDialog.FileName}");
        }
    }


    public void DebugText(string text)
    {
        ConsoleLog += $" {text}{Environment.NewLine}";
    }


    [RelayCommand]
    private void OutputPicker()
    {
        OpenFolderDialog dialog = new OpenFolderDialog
        {
            Title = "Choose output folder",
            Multiselect = false
        };
        if (dialog.ShowDialog() == true)
        {
            if (dialog.FolderName != null)
            {
                OutputPath = dialog.FolderName;
                DebugText($"Output folder {OutputPath}");
            }
            else
            {
                DebugText("Output folder is incorrect");
            }
        }
    }

    partial void OnSelectedImageChanged(ImageWork? value)
    {
        if (value == null) return;
        currentWork = value;

        if (currentWork.IsCropped)
        {
            ImageOriginal = currentWork.Cropped;
            Prompt = currentWork.PromptText;
        }
        else
        {
            ImageOriginal = currentWork.Original;
            Prompt = currentWork.PromptText;
        }
    }

    [RelayCommand]
    private void ApplyPrompt()
    {
        currentWork.PromptText = Prompt;
        DebugText($"Entered Prompt:  {Prompt}");
    }


    [RelayCommand]
    private void CropButton()
    {
    }

    [RelayCommand]
    private void SaveBut()
    {
        var savedFrame = _imageEditorService.SaveFrameFromVideo(CurrentSeconds, Prompt);
        CroppedImages.Add(savedFrame);
        DebugText($"Save prompt {savedFrame.PromptText}");
    }

    [RelayCommand]
    private void RemoveImage()
    {
        if (SelectedImage == null)
        {
            DebugText("Choose element from list");
            return;
        }

        CroppedImages.Remove(SelectedImage);
        SelectedImage = null;
        DebugText("Element removed");
    }


    [RelayCommand]
    private void GenerateButton()
    {
        DebugText("Generate button");
    }
}