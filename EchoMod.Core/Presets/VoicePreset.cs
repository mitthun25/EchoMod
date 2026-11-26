namespace EchoMod.Core.Presets;

public enum VoiceCategory
{
    Classics,
    Anime,
    Accents,
    Spooky,
    Robotic,
    Custom
}

public class VoicePreset
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconEmoji { get; set; } = "🎤";
    public VoiceCategory Category { get; set; } = VoiceCategory.Classics;

    // DSP Parameters
    public float PitchFactor { get; set; } = 1.0f;
    public float FormantFactor { get; set; } = 1.0f;
    public float Autotune { get; set; } = 0f;
    public float RobotFrequency { get; set; } = 0f;
    public float RobotMix { get; set; } = 0f;
    public float DistortionDrive { get; set; } = 0f;
    public float ReverbRoomSize { get; set; } = 0f;
    public float ReverbMix { get; set; } = 0f;
    public float EchoDelayMs { get; set; } = 0f;
    public float EchoMix { get; set; } = 0f;
    public float HighPassCutoffHz { get; set; } = 0f;
    public float LowPassCutoffHz { get; set; } = 0f;
    public bool ClarityEnabled { get; set; } = true;
    public float MasterGain { get; set; } = 1.0f;
}
