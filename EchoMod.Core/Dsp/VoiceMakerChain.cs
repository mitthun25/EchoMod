using NAudio.Wave;

namespace EchoMod.Core.Dsp;

/// <summary>
/// The live DSP processing chain for EchoMod (Voicemod Voice Maker).
/// Parameters can be adjusted in real time by the UI sliders.
/// </summary>
public sealed class VoiceMakerChain : ISampleProvider
{
    private readonly ISampleProvider _head;
    private readonly NoiseGate _noiseGate;
    private readonly FormantPitchShifter _pitch;
    private readonly RingModulator _ringMod;
    private readonly Distortion _distortion;
    private readonly Tremolo _tremolo;
    private readonly ModulatedDelay _modDelay;
    private readonly Echo _echo;
    private readonly Reverb _reverb;
    private readonly ToneFilter _filter;
    private readonly ClarityEnhancer _clarity;
    private readonly Gain _gain;

    public WaveFormat WaveFormat => _head.WaveFormat;

    public VoiceMakerChain(ISampleProvider monoSource)
    {
        _noiseGate = new NoiseGate(monoSource);
        _pitch = new FormantPitchShifter(_noiseGate);
        _ringMod = new RingModulator(_pitch);
        _distortion = new Distortion(_ringMod);
        _tremolo = new Tremolo(_distortion);
        _modDelay = new ModulatedDelay(_tremolo);
        _echo = new Echo(_modDelay);
        _reverb = new Reverb(_echo);
        _filter = new ToneFilter(_reverb);
        _clarity = new ClarityEnhancer(_filter);
        _gain = new Gain(_clarity);
        _head = _gain;
    }

    // Live Controls for Voicemod Voice Maker
    public float NoiseGateThreshold
    {
        get => _noiseGate.Threshold;
        set => _noiseGate.Threshold = value;
    }

    public float PitchFactor
    {
        get => _pitch.PitchFactor;
        set => _pitch.PitchFactor = Math.Clamp(value, 0.25f, 4.0f);
    }

    public float FormantFactor
    {
        get => _pitch.FormantFactor;
        set => _pitch.FormantFactor = value;
    }

    public float Autotune
    {
        get => _pitch.Autotune;
        set => _pitch.Autotune = Math.Clamp(value, 0f, 1f);
    }

    public float RobotFrequency
    {
        get => _ringMod.FrequencyHz;
        set => _ringMod.FrequencyHz = value;
    }

    public float RobotMix
    {
        get => _ringMod.Mix;
        set => _ringMod.Mix = Math.Clamp(value, 0f, 1f);
    }

    public float DistortionDrive
    {
        get => _distortion.Drive;
        set => _distortion.Drive = Math.Clamp(value, 0f, 1f);
    }

    public float ReverbRoomSize
    {
        get => _reverb.RoomSize;
        set => _reverb.RoomSize = Math.Clamp(value, 0f, 1f);
    }

    public float ReverbMix
    {
        get => _reverb.Mix;
        set => _reverb.Mix = Math.Clamp(value, 0f, 1f);
    }

    public float EchoDelayMs
    {
        get => _echo.DelayMs;
        set => _echo.DelayMs = Math.Clamp(value, 0f, 1000f);
    }

    public float EchoMix
    {
        get => _echo.Mix;
        set => _echo.Mix = Math.Clamp(value, 0f, 1f);
    }

    public float HighPassCutoffHz
    {
        get => _filter.HighPassHz;
        set => _filter.HighPassHz = value;
    }

    public float LowPassCutoffHz
    {
        get => _filter.LowPassHz;
        set => _filter.LowPassHz = value;
    }

    public bool ClarityEnabled
    {
        get => _clarity.Enabled;
        set => _clarity.Enabled = value;
    }

    public float MasterGain
    {
        get => _gain.Volume;
        set => _gain.Volume = Math.Clamp(value, 0f, 3.0f);
    }

    public void ResetToClean()
    {
        NoiseGateThreshold = 0.005f;
        PitchFactor = 1.0f;
        FormantFactor = 1.0f;
        Autotune = 0f;
        RobotFrequency = 0f;
        RobotMix = 0f;
        DistortionDrive = 0f;
        ReverbRoomSize = 0f;
        ReverbMix = 0f;
        EchoDelayMs = 0f;
        EchoMix = 0f;
        HighPassCutoffHz = 0f;
        LowPassCutoffHz = 0f;
        ClarityEnabled = true;
        MasterGain = 1.0f;
    }

    public int Read(float[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public int Read(Span<float> buffer) => _head.Read(buffer);
}
