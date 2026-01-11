using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Floatly_Linux.Models;
using Floatly_Linux.Utils;

namespace Floatly_Linux;

public partial class MainWindow : Window
{
    public static MainWindow? Instance { get; private set; }

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;
        this.Loaded += async (_, _) => { ServerLibrary.Initialize(); };
    }

    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        Prefs.LoginToken = Tbx_Token.Text;
        await ServerLibrary.SearchAsync(Tbx_Search.Text);
    }

    private async void SongSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (List_SongSearch.SelectedItem is Song song)
        {
            await ServerLibrary.Play(song);
        }
    }
}