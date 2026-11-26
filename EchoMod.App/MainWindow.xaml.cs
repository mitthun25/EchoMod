using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EchoMod.App.Views;
using EchoMod.Core.Audio;
using EchoMod.Core.Presets;
using NAudio.CoreAudioApi;

namespace EchoMod.App;

public partial class MainWindow : Window
{
    private readonly EchoAudioEngine _engine = new();
    private readonly VoiceboxView _voiceboxView;
    private readonly VoiceMakerView _voiceMakerView;
    private readonly SoundboardView _soundboardView;
    private readonly SettingsView _settingsView;

    private VoicePreset _currentPreset;

    public MainWindow()
    {
        InitializeComponent();

        _voiceboxView = new VoiceboxView();
        _voiceMakerView = new VoiceMakerView();
        _soundboardView = new SoundboardView();
        _settingsView = new SettingsView();

        _currentPreset = VoiceCatalog.GetAllPresets().First();
        TxtActiveVoice.Text = $"{_currentPreset.Name} {_currentPreset.IconEmoji}";

        // Hook up views
        _voiceboxView.OnVoiceSelected += SelectVoice;
        _settingsView.BindEngine(_engine);
        _settingsView.OnDevicesChanged += RestartAudioDevices;

        // Default view
        MainContent.Content = _voiceboxView;

        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        StartAudioWithDefaults();
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _engine.Dispose();
    }

    private void StartAudioWithDefaults()
    {
        var mics = AudioDeviceManager.GetMicrophones();
        var heads = AudioDeviceManager.GetHeadphones();

        var defaultMicInfo = mics.FirstOrDefault(m => m.IsDefault) ?? mics.FirstOrDefault();
        var defaultHeadInfo = heads.FirstOrDefault(h => h.IsDefault) ?? heads.FirstOrDefault();

        if (defaultMicInfo != null)
        {
            var micDev = AudioDeviceManager.GetDeviceById(defaultMicInfo.Id, DataFlow.Capture);
            var headDev = defaultHeadInfo != null ? AudioDeviceManager.GetDeviceById(defaultHeadInfo.Id, DataFlow.Render) : null;
            var cableDev = AudioDeviceManager.GetCableInput();

            if (micDev != null)
            {
                _engine.Start(micDev, headDev, cableDev);
                if (_engine.DspChain != null)
                {
                    _voiceMakerView.BindDsp(_engine.DspChain);
                    ApplyPresetToDsp(_currentPreset);
                }
            }
        }
    }

    private void RestartAudioDevices(string micId, string headId)
    {
        var micDev = AudioDeviceManager.GetDeviceById(micId, DataFlow.Capture);
        var headDev = AudioDeviceManager.GetDeviceById(headId, DataFlow.Render);
        var cableDev = AudioDeviceManager.GetCableInput();

        if (micDev != null)
        {
            _engine.Start(micDev, headDev, cableDev);
            if (_engine.DspChain != null)
            {
                _voiceMakerView.BindDsp(_engine.DspChain);
                ApplyPresetToDsp(_currentPreset);
            }
        }
    }

    private void SelectVoice(VoicePreset preset)
    {
        _currentPreset = preset;
        TxtActiveVoice.Text = $"{preset.Name} {preset.IconEmoji}";
        _voiceMakerView.LoadPreset(preset);
        ApplyPresetToDsp(preset);
    }

    private void ApplyPresetToDsp(VoicePreset preset)
    {
        if (_engine.DspChain == null) return;
        _engine.DspChain.PitchFactor = preset.PitchFactor;
        _engine.DspChain.FormantFactor = preset.FormantFactor;
        _engine.DspChain.RobotFrequency = preset.RobotFrequency;
        _engine.DspChain.RobotMix = preset.RobotMix;
        _engine.DspChain.DistortionDrive = preset.DistortionDrive;
        _engine.DspChain.ReverbRoomSize = preset.ReverbRoomSize;
        _engine.DspChain.ReverbMix = preset.ReverbMix;
        _engine.DspChain.EchoDelayMs = preset.EchoDelayMs;
        _engine.DspChain.HighPassCutoffHz = preset.HighPassCutoffHz;
        _engine.DspChain.LowPassCutoffHz = preset.LowPassCutoffHz;
        _engine.DspChain.ClarityEnabled = preset.ClarityEnabled;
        _engine.DspChain.MasterGain = preset.MasterGain;
    }

    private void SetNavSelection(Button active)
    {
        BtnNavVoicebox.Background = Brushes.Transparent;
        BtnNavVoiceMaker.Background = Brushes.Transparent;
        BtnNavSoundboard.Background = Brushes.Transparent;
        BtnNavSettings.Background = Brushes.Transparent;
        active.Background = (Brush)FindResource("CardHoverBrush");
    }

    private void NavVoicebox_Click(object sender, RoutedEventArgs e)
    {
        SetNavSelection(BtnNavVoicebox);
        MainContent.Content = _voiceboxView;
    }

    private void NavVoiceMaker_Click(object sender, RoutedEventArgs e)
    {
        SetNavSelection(BtnNavVoiceMaker);
        MainContent.Content = _voiceMakerView;
    }

    private void NavSoundboard_Click(object sender, RoutedEventArgs e)
    {
        SetNavSelection(BtnNavSoundboard);
        MainContent.Content = _soundboardView;
    }

    private void NavSettings_Click(object sender, RoutedEventArgs e)
    {
        SetNavSelection(BtnNavSettings);
        MainContent.Content = _settingsView;
    }

    private void TglVoiceChanger_Click(object sender, RoutedEventArgs e)
    {
        bool on = TglVoiceChanger.IsChecked == true;
        TglVoiceChanger.Content = on ? "ON" : "OFF";
        _engine.VoiceChangerEnabled = on;
        if (!on)
        {
            _engine.DspChain?.ResetToClean();
        }
        else
        {
            ApplyPresetToDsp(_currentPreset);
        }
    }

    private void TglHearMyself_Click(object sender, RoutedEventArgs e)
    {
        bool on = TglHearMyself.IsChecked == true;
        TglHearMyself.Content = on ? "ON" : "OFF";
        _engine.HearMyselfEnabled = on;
    }

    private void SliderMonitorVol_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        _engine.MonitorVolume = (float)SliderMonitorVol.Value;
    }

    private void TglMuteMic_Click(object sender, RoutedEventArgs e)
    {
        bool muted = TglMuteMic.IsChecked == true;
        _engine.IsMuted = muted;
        TglMuteMic.Content = muted ? "🔇 MUTED" : "🎤 MUTE MIC";
    }
}
