using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;
using kohya_ss_workspace_WPFver.Logic;

namespace kohya_ss_workspace_WPFver.Utils;

public class Saver
{
    private string ORIGINAL = "/original_";
    private string CROPPED = "/cropped_";
    private string PNG_FORMAT = ".png";
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };


    public async Task<ProjectState> OpenSave(string path)
    {
        string json = File.ReadAllText(path);
        ProjectState projectState = JsonSerializer.Deserialize<ProjectState>(json, _jsonOptions);
        return projectState;
    }


    public async Task SaveAs(ObservableCollection<ImageWork> images, string outputPath, string NewfileName)
    {
        List<ImageWorkState> imageWorkStates = new List<ImageWorkState>();
        if (!Directory.Exists(outputPath))
            Directory.CreateDirectory(outputPath);

        for (int i = 0; i < images.Count; i++)
        {
            string original_output = $"{outputPath}{ORIGINAL}_{i}{PNG_FORMAT}";
            string cropped_output = $"{outputPath}{CROPPED}_{i}{PNG_FORMAT}";


            if (images[i].IsCropped)
            {
                await Task.Run(() => SavePicture(images[i].Cropped, cropped_output));
            }
            else
            {
                await Task.Run(() => SavePicture(images[i].Original, original_output));
            }

            var state = new ImageWorkState()
            {
                Seconds = images[i].Seconds,
                IsImage = images[i].IsImage,
                SourceFileImageName = images[i].SourceFileImageName,
                Prompt = images[i].PromptText,
                IsCropped = images[i].IsCropped,
                Cropped_Path = images[i].IsCropped ? cropped_output : "",
                Original_Path = images[i].IsCropped ? "" : original_output
            };

            imageWorkStates.Add(state);
        }

        var projectState = new ProjectState()
        {
            NewFilename = NewfileName,
            Images = imageWorkStates
        };

        string json = JsonSerializer.Serialize(projectState, _jsonOptions);

        string jsonPath = Path.Combine(outputPath, "project.json");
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