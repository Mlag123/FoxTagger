using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FoxTagger.Ai;
using FoxTagger.Behaviors;
using FoxTagger.Logic;
using FoxTagger.Service;
using FoxTagger.Utils;
using Microsoft.Win32;
using Image = System.Windows.Controls.Image;

namespace FoxTagger;

public partial class MainViewModel : ObservableObject
{
    private readonly WindowService _windowService;

    private readonly ImageEditorService _imageEditorService;

    private readonly CroppingService _croppingService;

    private readonly ImageSaver _imageSaver;
    public CropBehavior SelectionRect { get; } = new();

    public PawsRenderingService PawsService { get; }

    private readonly Saver _saver = new();


    public MainViewModel(WindowService windowService, ImageEditorService imageEditorService,
        PawsRenderingService pawsRenderingService, CroppingService croppingService, ImageSaver imageSaver)
    {
        _windowService = windowService;
        _imageEditorService = imageEditorService;
        PawsService = pawsRenderingService;
        _croppingService = croppingService;
        _imageSaver = imageSaver;
    }


    [ObservableProperty] private string _prompt;

    [ObservableProperty] private string resolutionWidth;

    [ObservableProperty] private string resolutionHeight;

    [ObservableProperty] private BitmapSource imageOriginal;

    public ObservableCollection<ImageWork> CroppedImages { get; } = new();
    [ObservableProperty] private string consoleLog = string.Empty;
    [ObservableProperty] private string videoTimelineText = "00:00    res:0:0";

    [ObservableProperty] private int progressValue;
    [ObservableProperty] private int progressMax;
    [ObservableProperty] private bool isGenerating;

    //new
    [ObservableProperty] private double _currentSeconds;
    [ObservableProperty] private double _videoDuration;
    [ObservableProperty] private ImageWork? _selectedImage;
    [ObservableProperty] private bool isResize = true;


    [ObservableProperty] private String newFileName;

    public static string DEFAULT_RESOLUTION = "1024";
    private String imagePathSource;


    public string OutputFolder { get; set; }

    public string FolderToSource { get; set; }


    public MainViewModel()
    {
    }


    async partial void OnCurrentSecondsChanged(double value)
    {
        if (VideoDuration <= 0) return;

        var frame = await _imageEditorService.GetFrameFromSeconds(value);
        if (frame != null)
        {
            ImageOriginal = frame;
            UpdateTimeline(value, frame);
        }
    }


    [RelayCommand]
    private void CropCompleted(CropBehavior.CropResult cropData)
    {
        bool isImages = false;
        if (SelectedImage != null && SelectedImage.IsImage)
        {
            isImages = true;
        }

        if (ImageOriginal == null) return;
        //  if (SelectedImage.IsCropped) return;


        if (isImages)
        {
            var cropImage = _croppingService.CropImage(ImageOriginal, cropData.Selection,
                cropData.CanvasWidth,
                cropData.CanvasHeight);
            ImageOriginal = cropImage;
            SelectedImage.IsCropped = true;
            SelectedImage.Cropped = cropImage;
            return;
        }


        var croppedFrame = _croppingService.CropImage(
            ImageOriginal,
            cropData.Selection,
            cropData.CanvasWidth,
            cropData.CanvasHeight
        );

        var croppedImageWork = new ImageWork()
        {
            Original = ImageOriginal,
            Cropped = croppedFrame,
            PromptText = Prompt ?? string.Empty,
            IsCropped = true,
            Seconds = VideoDuration > 0 ? CurrentSeconds : -1
        };
        ImageOriginal = croppedFrame;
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
    private void ShowSettings()
    {
        _windowService.OpenSettings();
    }

    [RelayCommand]
    private async Task SaveAs()
    {
        OpenFolderDialog dialog = new OpenFolderDialog()
        {
            Title = "Save As...",
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            if (CroppedImages.Count <= 0)
            {
                DebugLog($"No images");
                return;
            }

            await _saver.SaveAs(CroppedImages, dialog.FolderName, FolderToSource, NewFileName, ResolutionWidth,
                ResolutionHeight);
        }
    }

    [RelayCommand]
    private async Task OpenAs()
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Json files (*.json)|*.json|All files (*.*)|*.*";
        if (openFileDialog.ShowDialog() == true)
        {
            await LoadSave(openFileDialog.FileName);
        }
    }

    private async Task LoadSave(string path)
    {
        ResetState();
        var loadState = await _saver.OpenSave(path);
        if (!string.IsNullOrWhiteSpace(loadState.VideoPath))
        {
            await LoadVideo(loadState.VideoPath);
        }

        NewFileName = loadState.NewFileName;
        ResolutionWidth = loadState.ResolutionWidth;
        ResolutionHeight = loadState.ResolutionHeight;

        foreach (var img in loadState.Images)
        {
            CroppedImages.Add(img);
        }

        ImageOriginal = CroppedImages[0].IsCropped ? CroppedImages[0].Cropped : CroppedImages[0].Original;
    }

    [RelayCommand]
    private void GitHubAction()
    {
        _windowService.OpenGithub();
    }

    [RelayCommand]
    private async Task ImagesPicker() //image folder picker
    {
        OpenFolderDialog dialog = new OpenFolderDialog
        {
            Title = "Choose folder",
            Multiselect = false
        };
        if (dialog.ShowDialog() == true)
        {
            imagePathSource = dialog.FolderName;

            await LoadImages(imagePathSource);

            DebugLog($"Images path {imagePathSource}");
        }
    }

    private async Task LoadImages(string path)
    {
        ResetState();
        var images = await _imageEditorService.getAllImagesFromPath(path);
        foreach (var img in images)
        {
            CroppedImages.Add(img);
        }
    }

    private async Task LoadImage(string path)
    {
        CroppedImages.Add(await _imageEditorService.getImageFromPath(path));
    }

    [RelayCommand]
    private void CleanProject()
    {
        ResetState();
    }

    private void ResetState()
    {
        CurrentSeconds = 0;
        VideoDuration = 0.0;
        CroppedImages.Clear();
        NewFileName = "";
        ResolutionWidth = "1024";
        ResolutionHeight = "1024";
        ImageOriginal = null;
        Prompt = "";
        ConsoleLog = "";
    }

    [RelayCommand]
    private async Task VideoPicker()
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Video files (*.mp4)|*.mp4|All files (*.*)|*.*";
        if (openFileDialog.ShowDialog() == true)
        {
            await LoadVideo(openFileDialog.FileName);

            DebugLog($"Loaded: {openFileDialog.FileName}");
        }
    }

    private async Task LoadVideo(string path)
    {
        ResetState();
        FolderToSource = path;
        CurrentSeconds = 0;
        VideoDuration = _imageEditorService.LoadVideo(path);
        UpdateTimeline(0, ImageOriginal);
        ImageOriginal = await _imageEditorService.GetFrameFromSeconds(0);
    }

    public void DebugLog(string text)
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
                OutputFolder = dialog.FolderName;
                DebugLog($"Output folder {OutputFolder}");
            }
            else
            {
                DebugLog("Output folder is incorrect");
            }
        }
    }

    partial void OnSelectedImageChanged(ImageWork? value)
    {
        if (value == null) return;
        // SelectedImage = value;


        if (SelectedImage.IsCropped)
        {
            ImageOriginal = SelectedImage.Cropped;
            Prompt = SelectedImage.PromptText;
        }
        else
        {
            ImageOriginal = SelectedImage.Original;
            Prompt = SelectedImage.PromptText;
        }
    }

    [RelayCommand]
    private void ApplyPrompt()
    {
        SelectedImage.PromptText = Prompt;
        DebugLog($"Entered Prompt:  {Prompt}");
    }

    private void ApplyPrompt(string[] prompt)
    {
        Prompt = $"{NewFileName}, {string.Join(", ", prompt)}";
        SelectedImage.PromptText = Prompt;
    }


    [RelayCommand]
    private async Task SaveBut()
    {
        var savedFrame = await _imageEditorService.SaveFrameFromVideo(CurrentSeconds, Prompt);
        CroppedImages.Add(savedFrame);
        DebugLog($"Save prompt {savedFrame.PromptText}");
    }

    [RelayCommand]
    private void RemoveImage()
    {
        if (SelectedImage == null)
        {
            DebugLog("Choose element from list");
            return;
        }

        CroppedImages.Remove(SelectedImage);
        SelectedImage = null;
        ImageOriginal = null;
        DebugLog("Element removed");
    }


    [RelayCommand]
    private void GenerateButton()
    {
        /*if (OutputFolder == null)
        {
            MessageBox.Show("Choose output folder!");
            return;
        }*/

        if (ResolutionWidth == null || ResolutionHeight == null)
        {
            DebugLog("Enter Resolution!");
            return;
        }

        if (string.IsNullOrEmpty(NewFileName))
        {
            DebugLog("File name is empty. Default 'untitled'");
            NewFileName = "untitled";
        }

        int w = int.Parse(ResolutionWidth), h = int.Parse(ResolutionHeight);
        if (w < 512 || h < 512 || w > 4096 || h > 4096)
        {
            w = 1024;
            h = 1024;
            SetDefaultResolution();
            DebugLog("Incorrect resolution \n Valid 512-4096 \n Install default 1024x1024");
        }


        DebugLog($"W: {w},  H: {h}");
        OpenFolderDialog openFolderDialog = new OpenFolderDialog();
        if (openFolderDialog.ShowDialog() == true)
        {
            DebugLog($"Generate to {openFolderDialog.FolderName}");

            _imageSaver.Generate(CroppedImages, NewFileName, openFolderDialog.FolderName, new Resolution(w, h),
                IsResize);
        }

        DebugLog("Generated!");
    }


    private void SetDefaultResolution()
    {
        ResolutionWidth = DEFAULT_RESOLUTION;
        ResolutionHeight = DEFAULT_RESOLUTION;
    }

    [RelayCommand]
    private void DragEnter(DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
            e.Effects = DragDropEffects.Copy;
        else
            e.Effects = DragDropEffects.None;

        e.Handled = true;
    }

    [RelayCommand]
    private async Task DragDrop(DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            return;

        var files = (string[])e.Data.GetData(DataFormats.FileDrop);
        string extension = Path.GetExtension(files[0]);
        if (extension == ".json")
        {
            await LoadSave(files[0]);
        }
        else if (extension == ".mp4" | extension == ".webm" | extension == ".avi")
        {
            await LoadVideo(files[0]);
        }
        else if (string.IsNullOrEmpty(extension))
        {
            await OpenImageArrayOrProject(files[0]);
        }
        else if (ImageEditorService.supportedExtensions.Contains(extension))
        {
            foreach (var file in files)
            {
                LoadImage(file);
            }
        }

        DebugLog($"{files[0]}");
    }

    private async Task OpenImageArrayOrProject(string path)
    {
        if (!Directory.Exists(path)) return;

        string jsonFilePath = Directory.EnumerateFiles(path, "*.json").FirstOrDefault();

        if (jsonFilePath != null)
        {
            await LoadSave(jsonFilePath);
        }

        else
        {
            await LoadImages(path);
        }
    }

    [RelayCommand]
    public async Task GeneratePrompt()
    {

        BitmapSource bitmapSource;
        if (SelectedImage.IsCropped)
        {
            bitmapSource = SelectedImage.Cropped;
        }
        else
        {
            bitmapSource = SelectedImage.Original;

        }

        var tags = await Task.Run(() => AiTaggerService.GetPrompt(bitmapSource));
        ApplyPrompt(tags);


    }

    [RelayCommand]

    public async Task GenerateAll()
    {
        foreach (var image in CroppedImages)
        {
            BitmapSource bitmapSource;

            if (image.IsCropped)
            {
                bitmapSource = image.Cropped;
            }
            else
            {
                bitmapSource = image.Original; // <-- Берем оригинал из ImageWork
            }

            // GetPrompt уже внутри использует Task.Run, так что Task.Run тут не нужен
            var tags = await Task.Run(() => AiTaggerService.GetPrompt(bitmapSource));

            // Присваиваем результат
            image.PromptText = $"{NewFileName}, {string.Join(", ", tags)}";

        }
    }


    [RelayCommand]
    private void YoutubeDownloaderOpen()
    {
        _windowService.OpenYoutubeDownloader();
    }
}