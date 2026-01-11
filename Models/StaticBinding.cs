using System.Collections.ObjectModel;

namespace Floatly_Linux.Models;

public static class StaticBinding
{
    // Current Playing
    public static Song CurrentSong = null;

    // Search
    public static ObservableCollection<Song> SearchSong = new();

    // Lyrics
    public static ObservableCollection<LyricList> LyricList = new();
}