namespace EchoMod.Core.Audio;

public class AudioDeviceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsVbCable { get; set; }

    public string DisplayName => Name + (IsDefault ? " (Default)" : "");

    public override string ToString() => DisplayName;
}
