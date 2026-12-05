using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using FoxTagger.Logic;

namespace FoxTagger.Utils;

public class Saver
{
    private string ORIGINAL = "orig_";
    private string CROPPED = "crop_";
    private string PNG_FORMAT = ".png";
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private FrameExtractor _frameExtractor = new FrameExtractor();

    public async Task<ProjectStateLoad?> OpenSave(string path)
    {
        ProjectStateLoad load;
        ObservableCollection<ImageWork?> imageArray = new ObservableCollection<ImageWork?>();
        await using var stream = File.OpenRead(path);
        ProjectState projectState = JsonSerializer.Deserialize<ProjectState>(stream, _jsonOptions);

        if (projectState.Images == null)
        {
            throw new NullReferenceException("No images found");
        }

        ImageWork imageWork;
        foreach (var img in projectState.Images)
        {
            imageWork = new ImageWork()
            {
                Seconds = img.Seconds,
                IsImage = img.IsImage,
                IsCropped = img.IsCropped,
                SourceFileImageName = img.SourceFileImageName,
                PromptText = img.Prompt,
                Cropped = img.IsCropped ? FrameExtractor.LoadBitmap(img.Cropped_Path) : null,
                Original = img.IsCropped ? null : FrameExtractor.LoadBitmap(img.Original_Path)
            };
            imageArray.Add(imageWork);
        }

        load = new ProjectStateLoad()
        {
            Images = imageArray.ToList(),
            NewFileName = projectState.NewFilename,
            VideoPath = projectState.VideoPath,
            OutputPath = projectState.OutputPath,
            ResolutionHeight = projectState.ResolutionHeight,
            ResolutionWidth = projectState.ResolutionWidth
        };


        return load;
    }


    public async Task SaveAs(ObservableCollection<ImageWork> _images, string _outputPath, string _videoPath,
        string _newfileName, string _resolutionWitdh, string _resolutionHeight)
    {
        if (string.IsNullOrEmpty(_newfileName))
        {
            return;
        }

        if (string.IsNullOrEmpty(_resolutionWitdh) | string.IsNullOrEmpty(_resolutionHeight))
        {
            _resolutionWitdh = MainViewModel.DEFAULT_RESOLUTION;
            _resolutionHeight = MainViewModel.DEFAULT_RESOLUTION;
        }

        string _path = Path.Combine(_outputPath, _newfileName);

        List<ImageWorkState> imageWorkStates = new List<ImageWorkState>();
        Directory.CreateDirectory(_path);

        for (int i = 0; i < _images.Count; i++)
        {
            string original_output = Path.Combine(_path, ORIGINAL + _newfileName + "_" + i + PNG_FORMAT);
            string cropped_output = Path.Combine(_path, CROPPED + _newfileName + "_" + i + PNG_FORMAT);
            // string original_output = $"{_path}{ORIGINAL}_{i}{PNG_FORMAT}";
            //string cropped_output = $"{_path}{CROPPED}_{i}{PNG_FORMAT}";


            if (_images[i].IsCropped)
            {
                await Task.Run(() => SavePicture(_images[i].Cropped, cropped_output));
            }
            else
            {
                await Task.Run(() => SavePicture(_images[i].Original, original_output));
            }

            var state = new ImageWorkState()
            {
                Seconds = _images[i].Seconds,
                IsImage = _images[i].IsImage,
                SourceFileImageName = _images[i].SourceFileImageName,
                Prompt = _images[i].PromptText,
                IsCropped = _images[i].IsCropped,
                Cropped_Path = _images[i].IsCropped ? cropped_output : "",
                Original_Path = _images[i].IsCropped ? "" : original_output
            };

            imageWorkStates.Add(state);
        }

        var projectState = new ProjectState()
        {
            NewFilename = _newfileName,
            VideoPath = _videoPath,
            ResolutionWidth = _resolutionWitdh,
            ResolutionHeight = _resolutionHeight,
            Images = imageWorkStates
        };

        string json = JsonSerializer.Serialize(projectState, _jsonOptions);

        string jsonPath = Path.Combine(_path, _newfileName + ".json");
        await File.WriteAllTextAsync(jsonPath, json);
    }

    private void SavePicture(BitmapSource source, string path)
    {
        try
        {
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(source));
            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                encoder.Save(stream);
            }
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}