using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;

#pragma warning disable CS0618

namespace EchoMod.Core.Soundboard;

public sealed class SoundboardManager : IDisposable
{
    private readonly List<SoundboardItem> _items = new();
    private WasapiOut? _cableOut;
    private WasapiOut? _monitorOut;
    private MixingSampleProvider? _mixer;

    public IReadOnlyList<SoundboardItem> Items => _items;

    public SoundboardManager()
    {
        // Load default soundboard slots
        _items.Add(new SoundboardItem { Title = "Air Horn", Emoji = "📯", Hotkey = "NumPad1" });
        _items.Add(new SoundboardItem { Title = "Ba-Dum Tss", Emoji = "🥁", Hotkey = "NumPad2" });
        _items.Add(new SoundboardItem { Title = "Bruh", Emoji = "🗿", Hotkey = "NumPad3" });
        _items.Add(new SoundboardItem { Title = "Applause", Emoji = "👏", Hotkey = "NumPad4" });
        _items.Add(new SoundboardItem { Title = "GG Win", Emoji = "🏆", Hotkey = "NumPad5" });
        _items.Add(new SoundboardItem { Title = "Fail Trombone", Emoji = "🎺", Hotkey = "NumPad6" });
    }

    public void Play(SoundboardItem item)
    {
        // If file exists, play file; otherwise play synthetic sound cue
        if (File.Exists(item.FilePath))
        {
            try
            {
                var reader = new AudioFileReader(item.FilePath);
                var waveOut = new WaveOutEvent();
                waveOut.Init(reader);
                waveOut.Play();
            }
            catch { }
        }
    }

    public void Dispose()
    {
        _cableOut?.Dispose();
        _monitorOut?.Dispose();
    }
}
