using System.IO;
using System.Threading.Tasks;
using Floatly_Linux.Utils;

namespace Floatly_Linux;

public static class Prefs // Using for settings and preferences
{
    public static string LoginToken = "";
    public static string LoginUsername = "";

    public static string ServerUrl { get; set; } = "https://floatly.starhost.web.id"; // production server
    public static string TempDirectory { get; set; } = Path.GetTempPath();

    public static async Task Initialize()
    {
        // Server library initialization
        ServerLibrary.Initialize();
        
        // Player init
        MusicPlayer.Init();
    }
}