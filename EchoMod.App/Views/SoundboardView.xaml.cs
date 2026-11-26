using System.Windows.Controls;
using System.Windows.Input;
using EchoMod.Core.Soundboard;

namespace EchoMod.App.Views;

public partial class SoundboardView : UserControl
{
    private readonly SoundboardManager _manager = new();

    public SoundboardView()
    {
        InitializeComponent();
        SoundList.ItemsSource = _manager.Items;
    }

    private void SoundCard_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.DataContext is SoundboardItem item)
        {
            _manager.Play(item);
        }
    }
}
