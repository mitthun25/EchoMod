namespace EchoMod.Core.Soundboard;

public class SoundboardItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = string.Empty;
    public string Emoji { get; set; } = "📢";
    public string FilePath { get; set; } = string.Empty;
    public string Hotkey { get; set; } = string.Empty;
    public float Volume { get; set; } = 1.0f;
}
