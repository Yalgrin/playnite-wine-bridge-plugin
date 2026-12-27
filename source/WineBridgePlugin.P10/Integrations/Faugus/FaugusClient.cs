using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Playnite.SDK;
using WineBridgePlugin.Settings;

namespace WineBridgePlugin.Integrations.Faugus
{
    public static class FaugusClient
    {
        private static readonly ILogger Logger = LogManager.GetLogger();

        public static List<FaugusInstalledGame> GetInstalledGames()
        {
            var path = WineBridgeSettings.FaugusDataPathLinux;
            if (path == null)
            {
                Logger.Warn("Faugus data path not set.");
                return new List<FaugusInstalledGame>();
            }

            var installedPath = Path.Combine(path, @"games.json");
            if (!File.Exists(installedPath))
            {
                Logger.Warn("Game data in Faugus not found.");
                return new List<FaugusInstalledGame>();
            }

            var installedGames =
                JsonConvert.DeserializeObject<List<FaugusInstalledGame>>(File.ReadAllText(installedPath)) ??
                new List<FaugusInstalledGame>();

            var onlyNonSteamGames = installedGames.Where(game => game.Runner != "Steam").ToList();

            Logger.Debug($"Found {onlyNonSteamGames.Count} non-Steam games installed via Faugus...");

            return onlyNonSteamGames;
        }
    }

    public class FaugusInstalledGame
    {
        [JsonProperty(PropertyName = "gameid")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "prefix")]
        public string InstallPath { get; set; }

        [JsonProperty(PropertyName = "title")] public string Name { get; set; }

        [JsonProperty(PropertyName = "runner")]
        public string Runner { get; set; }
    }
}