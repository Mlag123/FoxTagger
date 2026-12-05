using System.Collections.ObjectModel;
using FoxTagger.Logic;

namespace FoxTagger.Utils;

public class ProjectState
{
    public string NewFilename { get; set; }
    public string VideoPath { get; set; }
    public string OutputPath { get; set; }
    public string ResolutionWidth { get; set; }
    public string ResolutionHeight { get; set; }
    
    public List<ImageWorkState> Images { get; set; } = new();
}

public class ProjectStateLoad
{
    public string NewFileName { get; set; }
    public string VideoPath { get; set; }
    public string OutputPath { get; set; }
    public string ResolutionWidth { get; set; }
    public string ResolutionHeight { get; set; }
    public List<ImageWork> Images { get; set; } = new();
}

public class ImageWorkState
{
    public string Cropped_Path { get; set; }
    public string Original_Path { get; set; }
    public double Seconds { get; set; }
    public bool IsImage { get; set; }
    public string SourceFileImageName { get; set; }
    public string Prompt { get; set; }
    public bool IsCropped { get; set; }
}