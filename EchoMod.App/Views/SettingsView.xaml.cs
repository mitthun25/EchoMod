using System.Windows.Controls;
using System.Windows.Threading;
using EchoMod.Core.Audio;
using NAudio.CoreAudioApi;

namespace EchoMod.App.Views;

public partial class SettingsView : UserControl
{
    private EchoAudioEngine? _engine;
    private readonly DispatcherTimer _meterTimer = new();

    public event Action<string, string>? OnDevicesChanged;

    public SettingsView()
    {
        InitializeComponent();
        LoadDevices();

        _meterTimer.Interval = TimeSpan.FromMilliseconds(50);
        _meterTimer.Tick += (s, e) =>
        {
            if (_engine != null && _engine.IsRunning)
            {
                PbMicLevel.Value = _engine.InputLevel;
            }
        };
        _meterTimer.Start();
    }

    public void BindEngine(EchoAudioEngine engine)
    {
        _engine = engine;
    }

    private void LoadDevices()
    {
        var mics = AudioDeviceManager.GetMicrophones();
        CmbMicrophone.ItemsSource = mics;
        CmbMicrophone.SelectedItem = mics.FirstOrDefault(m => m.IsDefault) ?? mics.FirstOrDefault();

        var render = AudioDeviceManager.GetHeadphones();
        CmbHeadphones.ItemsSource = render;
        CmbHeadphones.SelectedItem = render.FirstOrDefault(r => r.IsDefault) ?? render.FirstOrDefault();

        bool hasCable = AudioDeviceManager.IsVbCableInstalled();
        TxtCableStatus.Text = hasCable
            ? "VB-CABLE Driver Active: Ready for Discord and Games"
            : "VB-CABLE Not Found. Please install VB-CABLE driver to route to Discord.";
    }

    private void CmbMicrophone_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        TriggerDeviceChange();
    }

    private void CmbHeadphones_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        TriggerDeviceChange();
    }

    private void TriggerDeviceChange()
    {
        if (CmbMicrophone.SelectedItem is AudioDeviceInfo mic &&
            CmbHeadphones.SelectedItem is AudioDeviceInfo hp)
        {
            OnDevicesChanged?.Invoke(mic.Id, hp.Id);
        }
    }

    private void SliderGate_ValueChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtGate == null) return;
        float val = (float)SliderGate.Value;
        TxtGate.Text = $"{val * 100:F1}%";
        if (_engine?.DspChain != null)
        {
            _engine.DspChain.NoiseGateThreshold = val;
        }
    }
}
