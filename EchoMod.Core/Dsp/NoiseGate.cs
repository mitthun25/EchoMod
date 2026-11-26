using NAudio.Wave;

namespace EchoMod.Core.Dsp;

public class NoiseGate : ISampleProvider
{
    private readonly ISampleProvider _source;
    private float _threshold = 0.01f;
    private float _envelope = 0f;
    private const float Attack = 0.01f;
    private const float Release = 0.05f;

    public WaveFormat WaveFormat => _source.WaveFormat;

    public float Threshold
    {
        get => _threshold;
        set => _threshold = Math.Clamp(value, 0f, 0.2f);
    }

    public NoiseGate(ISampleProvider source)
    {
        _source = source;
    }

    public int Read(float[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public int Read(Span<float> buffer)
    {
        int read = _source.Read(buffer);
        if (_threshold <= 0.0001f) return read;

        for (int i = 0; i < read; i++)
        {
            float abs = Math.Abs(buffer[i]);
            if (abs > _envelope)
                _envelope += Attack * (abs - _envelope);
            else
                _envelope -= Release * _envelope;

            float gain = _envelope > _threshold ? 1f : (_envelope / _threshold);
            gain = gain * gain; // smooth quadratic attenuation
            buffer[i] *= gain;
        }

        return read;
    }
}
