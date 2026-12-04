using System.Collections.ObjectModel;

namespace FoxTagger.Logic;

public class PojectState
{

    private string videoFilePath {get; set;}
    private ObservableCollection<ImageWork> images;
}