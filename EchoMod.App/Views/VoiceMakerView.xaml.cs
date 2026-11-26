using System.Windows;
using System.Windows.Controls;
using EchoMod.Core.Dsp;
using EchoMod.Core.Presets;

namespace EchoMod.App.Views;

public partial class VoiceMakerView : UserControl
{
    private VoiceMakerChain? _dsp;

    public VoiceMakerView()
    {
        InitializeComponent();
    }

    public void BindDsp(VoiceMakerChain dsp)
    {
        _dsp = dsp;
    }

    public void LoadPreset(VoicePreset preset)
    {
        // Pitch factor to semitones
        float semitones = MathF.Round(12f * MathF.Log2(preset.PitchFactor));
        SliderPitch.Value = semitones;
        SliderFormant.Value = preset.FormantFactor;
        SliderRobot.Value = preset.RobotFrequency;
        SliderDistortion.Value = preset.DistortionDrive;
        SliderReverb.Value = preset.ReverbMix;
        SliderEcho.Value = preset.EchoDelayMs;
        ChkClarity.IsChecked = preset.ClarityEnabled;
        SliderGain.Value = preset.MasterGain;
    }

    private void SliderPitch_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtPitch == null) return;
        float semi = (float)SliderPitch.Value;
        float factor = MathF.Pow(2f, semi / 12f);
        TxtPitch.Text = $"{semi:+0;-0;0} Semitones ({factor:F2}x)";
        if (_dsp != null) _dsp.PitchFactor = factor;
    }

    private void SliderFormant_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtFormant == null) return;
        float factor = (float)SliderFormant.Value;
        string desc = factor > 1.05f ? "Higher / Anime" : (factor < 0.95f ? "Deeper / Chest" : "Natural");
        TxtFormant.Text = $"{factor:F2}x ({desc})";
        if (_dsp != null) _dsp.FormantFactor = factor;
    }

    private void SliderRobot_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtRobot == null) return;
        float freq = (float)SliderRobot.Value;
        TxtRobot.Text = freq <= 1f ? "Off" : $"{freq:F0} Hz";
        if (_dsp != null)
        {
            _dsp.RobotFrequency = freq;
            _dsp.RobotMix = freq > 1f ? 0.8f : 0f;
        }
    }

    private void SliderDistortion_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtDistortion == null) return;
        float drive = (float)SliderDistortion.Value;
        TxtDistortion.Text = $"{drive * 100:F0}%";
        if (_dsp != null) _dsp.DistortionDrive = drive;
    }

    private void SliderReverb_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtReverb == null) return;
        float mix = (float)SliderReverb.Value;
        TxtReverb.Text = $"{mix * 100:F0}%";
        if (_dsp != null)
        {
            _dsp.ReverbMix = mix;
            _dsp.ReverbRoomSize = mix * 0.9f;
        }
    }

    private void SliderEcho_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtEcho == null) return;
        float ms = (float)SliderEcho.Value;
        TxtEcho.Text = ms <= 5 ? "Off" : $"{ms:F0} ms";
        if (_dsp != null)
        {
            _dsp.EchoDelayMs = ms;
            _dsp.EchoMix = ms > 5 ? 0.35f : 0f;
        }
    }

    private void ChkClarity_Click(object sender, RoutedEventArgs e)
    {
        if (_dsp != null) _dsp.ClarityEnabled = ChkClarity.IsChecked == true;
    }

    private void SliderGain_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtGain == null) return;
        float gain = (float)SliderGain.Value;
        TxtGain.Text = $"{gain * 100:F0}%";
        if (_dsp != null) _dsp.MasterGain = gain;
    }
}
