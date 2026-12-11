using System.IO;
using System.Text.Json;

namespace FoxTagger.Utils;

public class ConfigureService
{
    private string path = "./config.json";
    private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    private Config config;

    public ConfigureService()
    {
        config = new Config()
        {
            DisablePaws = false,
            FirstPawColor = "",
            SecondPawColor = "",
            Language = "en",
            AITaggerEndPointIpPort = "",
            KohyassEndPointIpPort = "",
            ComfyuiEndPointIpPort = ""
        };
        Save();
    }


    public void setPawEnable(bool state)
    {
        config.DisablePaws = state;
        Save();
    }

    public void setFirstPawColor(string color)
    {
        config.FirstPawColor = color;
        Save();
    }

    public void setSecondPawColor(string color)
    {
        config.SecondPawColor = color;
        Save();
    }

    public void setLanguage(string language)
    {
        config.Language = language;
        Save();
    }

    public void setAITaggerEndPointIpPort(string ipPort)
    {
        config.AITaggerEndPointIpPort = ipPort;
        Save();
    }

    public void setKohyassEndPointIpPort(string ipPort)
    {
        config.KohyassEndPointIpPort = ipPort;
        Save();
    }

    public void setComfyuiEndPointIpPort(string ipPort)
    {
        config.ComfyuiEndPointIpPort = ipPort;
        Save();
    }


    private void Save()
    {
        string json = JsonSerializer.Serialize<Config>(config, _jsonOptions);

        File.WriteAllText(path, json);
    }
}