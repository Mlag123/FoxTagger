namespace FoxTagger.Utils;

public class Config
{
    public bool DisablePaws { get; set; } = false;
    public string FirstPawColor { get; set; } = "";
    public string SecondPawColor { get; set; } = "";
    public string Language { get; set; } = "";
    public string AITaggerEndPointIpPort { get; set; } = "";
    public string KohyassEndPointIpPort { get; set; } = "";
    public string ComfyuiEndPointIpPort { get; set; } = "";

}