using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using EchoMod.Core.Dsp;

#pragma warning disable CS0618

namespace EchoMod.Core.Audio;

public sealed class EchoAudioEngine : IDisposable
{
    private const int BufferMs = 20;

    private WasapiCapture? _capture;
    private WasapiOut? _cableOutput;
    private WasapiOut? _monitorOutput;

    private BufferedWaveProvider? _captureBuffer;
    private VoiceMakerChain? _dspChain;
    private VolumeSampleProvider? _monitorVolume;

    private bool _voiceChangerEnabled = true;
    private bool _hearMyselfEnabled = true;
    private bool _isMuted = false;
    private float _monitorGain = 1.0f;

    public bool IsRunning => _capture != null;

    public bool VoiceChangerEnabled
    {
        get => _voiceChangerEnabled;
        set => _voiceChangerEnabled = value;
    }

    public bool HearMyselfEnabled
    {
        get => _hearMyselfEnabled;
        set
        {
            _hearMyselfEnabled = value;
            if (_monitorVolume != null)
                _monitorVolume.Volume = _hearMyselfEnabled ? _monitorGain : 0f;
        }
    }

    public float MonitorVolume
    {
        get => _monitorGain;
        set
        {
            _monitorGain = Math.Clamp(value, 0f, 2.0f);
            if (_monitorVolume != null && _hearMyselfEnabled)
                _monitorVolume.Volume = _monitorGain;
        }
    }

    public bool IsMuted
    {
        get => _isMuted;
        set => _isMuted = value;
    }

    public float InputLevel { get; private set; }
    public float OutputLevel { get; private set; }

    public VoiceMakerChain? DspChain => _dspChain;

    public event Action<Exception>? OnError;

    public void Start(MMDevice micDevice, MMDevice? headphonesDevice, MMDevice? cableInputDevice)
    {
        Stop();

        try
        {
            _capture = new WasapiCapture(micDevice, useEventSync: true, audioBufferMillisecondsLength: BufferMs);
            var format = _capture.WaveFormat;

            _captureBuffer = new BufferedWaveProvider(format, TimeSpan.FromMilliseconds(500))
            {
                DiscardOnBufferOverflow = true
            };

            ISampleProvider chain = _captureBuffer.ToSampleProvider();
            if (format.Channels == 2)
                chain = new StereoToMonoSampleProvider(chain) { LeftVolume = 0.5f, RightVolume = 0.5f };

            _dspChain = new VoiceMakerChain(chain);
            var stereoOut = new MonoToStereoSampleProvider(_dspChain);

            // Audio splitter for CABLE and Monitor
            _capture.DataAvailable += (s, a) =>
            {
                if (_isMuted) return;

                // Calculate input VU meter
                float peak = 0;
                var bytes = a.Buffer;
                int len = a.BytesRecorded;
                if (format.BitsPerSample == 32)
                {
                    for (int i = 0; i < len; i += 4)
                    {
                        float val = Math.Abs(BitConverter.ToSingle(bytes, i));
                        if (val > peak) peak = val;
                    }
                }
                else if (format.BitsPerSample == 16)
                {
                    for (int i = 0; i < len; i += 2)
                    {
                        short val = BitConverter.ToInt16(bytes, i);
                        float norm = Math.Abs(val / 32768f);
                        if (norm > peak) peak = norm;
                    }
                }
                InputLevel = peak;

                _captureBuffer.AddSamples(a.Buffer, 0, a.BytesRecorded);
            };

            // 1. Output to VB-CABLE Input (for Discord, Roblox, Games)
            if (cableInputDevice != null)
            {
                _cableOutput = new WasapiOut(cableInputDevice, AudioClientShareMode.Shared, useEventSync: true, latency: BufferMs);
                _cableOutput.Init(stereoOut);
                _cableOutput.Play();
            }

            // 2. Output to Headphones (Hear Myself)
            if (headphonesDevice != null)
            {
                _monitorVolume = new VolumeSampleProvider(stereoOut)
                {
                    Volume = _hearMyselfEnabled ? _monitorGain : 0f
                };

                _monitorOutput = new WasapiOut(headphonesDevice, AudioClientShareMode.Shared, useEventSync: true, latency: BufferMs);
                _monitorOutput.Init(_monitorVolume);
                _monitorOutput.Play();
            }

            _capture.StartRecording();
        }
        catch (Exception ex)
        {
            Stop();
            OnError?.Invoke(ex);
        }
    }

    public void Stop()
    {
        try { _capture?.StopRecording(); } catch { }
        try { _cableOutput?.Stop(); } catch { }
        try { _monitorOutput?.Stop(); } catch { }

        _capture?.Dispose();
        _cableOutput?.Dispose();
        _monitorOutput?.Dispose();

        _capture = null;
        _cableOutput = null;
        _monitorOutput = null;
        _captureBuffer = null;
        _dspChain = null;
    }

    public void Dispose() => Stop();
}
