using System.Windows.Controls;
using System.Windows.Input;
using EchoMod.Core.Presets;

namespace EchoMod.App.Views;

public partial class VoiceboxView : UserControl
{
    private List<VoicePreset> _allVoices = new();
    public event Action<VoicePreset>? OnVoiceSelected;

    public VoiceboxView()
    {
        InitializeComponent();
        _allVoices = VoiceCatalog.GetAllPresets();
        ApplyFilter();
    }

    private void ApplyFilter(string? category = null, string? query = null)
    {
        var filtered = _allVoices.AsEnumerable();

        if (!string.IsNullOrEmpty(category) && category != "All")
        {
            if (Enum.TryParse<VoiceCategory>(category, out var cat))
                filtered = filtered.Where(v => v.Category == cat);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            filtered = filtered.Where(v => v.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                           v.Description.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        PresetsList.ItemsSource = filtered.ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilter(query: SearchBox.Text);
    }

    private void Category_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string cat)
        {
            ApplyFilter(category: cat, query: SearchBox.Text);
        }
    }

    private void VoiceCard_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.DataContext is VoicePreset preset)
        {
            OnVoiceSelected?.Invoke(preset);
        }
    }
}
