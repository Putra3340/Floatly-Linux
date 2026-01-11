using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Floatly_Linux.Models;
using Floatly_Linux.Utils;
using LibVLCSharp.Shared;

namespace Floatly_Linux;

public static class MusicPlayer
{
    public static DispatcherTimer timer =
        new DispatcherTimer // set it to very low if building a music player with lyrics support
        {
            Interval = TimeSpan.FromMilliseconds(50) // more low more accuracy & heavy (also depends on the lyrics list)
        };

    // moved to static binding
    //public static List<LyricList> lyricslist = new(); // This will hold the parsed lyrics

    #region Events

    public static LyricList CurrentActiveLyrics
    {
        get => field;
        set
        {
            if (!Equals(field, value))
            {
                field = value;
                CurrentLyricsChanged?.Invoke(null, value);
            }
        }
    }

    private static LyricList emptylyric = new LyricList(); // just handle blank lyric

    public static event EventHandler<LyricList> CurrentLyricsChanged;
    // This event will be triggered when the lyrics change

    #endregion

    #region Player Thing

    // Music
    public static LibVLC _libVlc;
    public static MediaPlayer Player;

    public static void Init()
    {
        Core.Initialize();
        _libVlc = new LibVLC();
        Player = new MediaPlayer(_libVlc);

        MainWindow.Instance.VideoPlayer.MediaPlayer = Player;
    }

    // Play from static binding
    public async static void Play()
    {
        if (Player == null)
        {
            Core.Initialize();
            _libVlc = new LibVLC();
            Player = new MediaPlayer(_libVlc);

            MainWindow.Instance.VideoPlayer.MediaPlayer = Player;
        }

        // Setup lyrics first
        timer.Stop();
        CurrentActiveLyrics = emptylyric; // Clear current lyrics
        var parsed = await SRTParser.ParseSRT(StaticBinding.CurrentSong.Lyrics);

        Dispatcher.UIThread.Invoke(() =>
        {
            StaticBinding.LyricList.Clear();
            foreach (var line in parsed)
                StaticBinding.LyricList.Add(line);
        });
        try
        {
            var media = new Media(_libVlc,
                new Uri(StaticBinding.CurrentSong.MoviePath ?? StaticBinding.CurrentSong.Music));
            Player.Play(media);
            timer.Tick += LyricsTick;
            timer.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public static void LyricsTick(object s, EventArgs e)
    {
        // support when player position changed
        var current = TimeSpan.FromMilliseconds(Player.Time);

        var entry = StaticBinding.LyricList
            .FirstOrDefault(x => current >= x.Start && current <= x.End);
        if (entry == null)
            return;
        if (!string.IsNullOrEmpty(entry.Text) || !string.IsNullOrEmpty(entry.Text2)) // or check entry.start != default
        {
            CurrentActiveLyrics = entry;
        }
    }

    public static async Task HotReloadLyrics(string content)
    {
        var parsed = await SRTParser.ParseSRT(content, true);

        Dispatcher.UIThread.Invoke(() =>
        {
            StaticBinding.LyricList.Clear();
            foreach (var line in parsed)
                StaticBinding.LyricList.Add(line);
        });
    }

    public static void Pause() => Player.Pause();
    public static void Stop() => Player.Stop();

    #endregion
}