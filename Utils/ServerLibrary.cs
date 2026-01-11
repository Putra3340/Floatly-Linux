using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Floatly_Linux.Api;
using Floatly_Linux.Models;

namespace Floatly_Linux.Utils;

public static class ServerLibrary
{
    private static ListBox? SongListSearch;

    public static void Initialize()
    {
        SongListSearch = MainWindow.Instance?.List_SongSearch;
    }

    public static async Task SearchAsync(string query)
    {
        var lib = await ApiLibrary.Search(query);
        Dispatcher.UIThread.Invoke(() =>
        {
            StaticBinding.SearchSong.Clear();
            foreach (var song in lib.Songs)
                StaticBinding.SearchSong.Add(song);
            SongListSearch.ItemsSource = StaticBinding.SearchSong;
        });
    }

    public static async Task Play(Song song)
    {
            StaticBinding.LyricList.Clear();
            StaticBinding.CurrentSong = await ApiLibrary.Play(song.Id);
            MusicPlayer.Play();
    }
}