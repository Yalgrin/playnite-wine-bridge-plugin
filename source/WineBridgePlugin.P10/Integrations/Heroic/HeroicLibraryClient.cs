using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Playnite.SDK;
using WineBridgePlugin.Integrations.Steam;
using WineBridgePlugin.Settings;

namespace WineBridgePlugin.Integrations.Heroic
{
    public static class HeroicLibraryClient
    {
        private static readonly ILogger Logger = LogManager.GetLogger();

        public static List<HeroicInstalledGame> GetInstalledGogGames()
        {
            var path = WineBridgeSettings.HeroicDataPathLinux;
            if (path == null)
            {
                Logger.Warn("Heroic installation path not set.");
                return new List<HeroicInstalledGame>();
            }

            var installedPath = Path.Combine(path, @"gog_store\installed.json");
            var libraryPath = Path.Combine(path, @"store_cache\gog_library.json");
            if (!File.Exists(installedPath) || !File.Exists(libraryPath))
            {
                Logger.Warn("GOG data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var installedGogGames =
                JsonConvert.DeserializeObject<HeroicInstalledGogGames>(File.ReadAllText(installedPath))
                    ?.InstalledGames ??
                new List<HeroicInstalledGogGame>();
            if (installedGogGames.Count == 0)
            {
                Logger.Debug($"Found {installedGogGames.Count} installed GOG games in Heroic.");
                return new List<HeroicInstalledGame>();
            }

            var libraryGogGames =
                JsonConvert.DeserializeObject<HeroicLibraryGogGames>(File.ReadAllText(libraryPath))?.Games ??
                new List<HeroicLibraryGogGame>();
            var libraryGamesMap = libraryGogGames.ToDictionary(game => game.AppId, game => game);
            var result = new List<HeroicInstalledGame>();
            foreach (var game in installedGogGames)
            {
                if (game.AppId == null || game.InstallPath == null)
                {
                    continue;
                }

                var libraryGame = libraryGamesMap[game.AppId];
                if (libraryGame?.Name != null)
                {
                    result.Add(new HeroicInstalledGame
                    {
                        AppId = game.AppId,
                        InstallPath = game.InstallPath,
                        Name = libraryGame.Name,
                        Platform = HeroicPlatform.Gog
                    });
                }
            }

            Logger.Debug($"Found {result.Count} installed GOG games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstallAmazonGames()
        {
            var path = WineBridgeSettings.HeroicDataPathLinux;
            if (path == null)
            {
                Logger.Warn("Heroic installation path not set.");
                return new List<HeroicInstalledGame>();
            }

            var installedPath = Path.Combine(path, @"nile_config\nile\installed.json");
            var libraryPath = Path.Combine(path, @"nile_config\nile\library.json");
            if (!File.Exists(installedPath) || !File.Exists(libraryPath))
            {
                Logger.Warn("Amazon data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var installedAmazonGames =
                JsonConvert.DeserializeObject<HeroicInstalledAmazonGames>(File.ReadAllText(installedPath)) ??
                new List<HeroicInstalledAmazonGame>();
            if (installedAmazonGames.Count == 0)
            {
                Logger.Debug($"Found {installedAmazonGames.Count} installed Amazon games in Heroic.");
                return new List<HeroicInstalledGame>();
            }

            var libraryGogGames =
                JsonConvert.DeserializeObject<HeroicLibraryAmazonGames>(File.ReadAllText(libraryPath)) ??
                new List<HeroicLibraryAmazonGame>();
            var libraryGamesMap = libraryGogGames.Where(g => g.Product?.AppId != null)
                .ToDictionary(game => game.Product.AppId, game => game);
            var result = new List<HeroicInstalledGame>();
            foreach (var game in installedAmazonGames)
            {
                if (game.AppId == null || game.InstallPath == null)
                {
                    continue;
                }

                var libraryGame = libraryGamesMap[game.AppId];
                if (libraryGame?.Product?.Name != null)
                {
                    result.Add(new HeroicInstalledGame
                    {
                        AppId = game.AppId,
                        InstallPath = game.InstallPath,
                        Name = libraryGame.Product.Name,
                        Platform = HeroicPlatform.Amazon
                    });
                }
            }

            Logger.Debug($"Found {result.Count} installed Amazon games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstallEpicGames()
        {
            var path = WineBridgeSettings.HeroicDataPathLinux;
            if (path == null)
            {
                Logger.Warn("Heroic installation path not set.");
                return new List<HeroicInstalledGame>();
            }

            var installedPath = Path.Combine(path, @"legendaryConfig\legendary\installed.json");
            if (!File.Exists(installedPath))
            {
                Logger.Warn("Epic data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var installedGogGames =
                JsonConvert.DeserializeObject<HeroicInstalledEpicGames>(File.ReadAllText(installedPath))?.Values
                    .ToList() ??
                new List<HeroicInstalledEpicGame>();
            if (installedGogGames.Count == 0)
            {
                Logger.Debug($"Found {installedGogGames.Count} installed Epic games in Heroic.");
                return new List<HeroicInstalledGame>();
            }

            var result = new List<HeroicInstalledGame>();
            foreach (var game in installedGogGames)
            {
                if (game.AppId == null || game.InstallPath == null || game.Name == null)
                {
                    continue;
                }

                result.Add(new HeroicInstalledGame
                {
                    AppId = game.AppId,
                    InstallPath = game.InstallPath,
                    Name = game.Name,
                    Platform = HeroicPlatform.Epic
                });
            }

            Logger.Debug($"Found {result.Count} installed Epic games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstallCustomGames()
        {
            var path = WineBridgeSettings.HeroicDataPathLinux;
            if (path == null)
            {
                Logger.Warn("Heroic installation path not set.");
                return new List<HeroicInstalledGame>();
            }

            var installedPath = Path.Combine(path, @"sideload_apps\library.json");
            if (!File.Exists(installedPath))
            {
                Logger.Warn("Custom game data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var installedGogGames =
                JsonConvert.DeserializeObject<HeroicInstalledCustomGames>(File.ReadAllText(installedPath))
                    ?.InstalledGames ??
                new List<HeroicInstalledCustomGame>();
            if (installedGogGames.Count == 0)
            {
                Logger.Debug($"Found {installedGogGames.Count} installed custom games in Heroic.");
                return new List<HeroicInstalledGame>();
            }

            var result = new List<HeroicInstalledGame>();
            foreach (var game in installedGogGames)
            {
                if (game.AppId == null || game.InstallPath == null || game.Name == null)
                {
                    continue;
                }

                result.Add(new HeroicInstalledGame
                {
                    AppId = game.AppId,
                    InstallPath = game.InstallPath,
                    Name = game.Name,
                    Platform = HeroicPlatform.Custom
                });
            }

            Logger.Debug($"Found {result.Count} installed custom games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstalledSteamGames()
        {
            var installed = ReadJson("steam_store", "installed.json");
            var games = GetArray(installed, "installed");
            if (games == null)
            {
                Logger.Warn("Steam game data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var titles = GetSteamTitles();
            var result = new List<HeroicInstalledGame>();
            foreach (var game in games.OfType<JObject>())
            {
                var appId = GetString(game, "appName");
                var installPath = GetString(game, "install_path");
                if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(installPath) ||
                    SteamUtils.ExcludedSteamIds.Contains(appId))
                {
                    continue;
                }

                titles.TryGetValue(appId, out var title);
                result.Add(new HeroicInstalledGame
                {
                    AppId = appId,
                    InstallPath = installPath,
                    Name = title ?? GetString(game, "title") ?? appId,
                    Platform = HeroicPlatform.Steam
                });
            }

            Logger.Debug($"Found {result.Count} installed Steam games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstalledItchIoGames()
        {
            var library = ReadJson("store_cache", "itchio_library.json");
            var games = GetArray(library, "library");
            if (games == null)
            {
                Logger.Warn("Itch.io game data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var result = new List<HeroicInstalledGame>();
            foreach (var game in games.OfType<JObject>())
            {
                if (GetBool(game, "is_installed") == false)
                {
                    continue;
                }

                var appId = GetString(game, "app_name");
                if (appId?.StartsWith("itchio-") ?? false)
                {
                    appId = appId.Substring("itchio-".Length);
                }

                var installPath = game["install"]?["install_path"]?.Value<string>();
                if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(installPath))
                {
                    continue;
                }

                result.Add(new HeroicInstalledGame
                {
                    AppId = appId,
                    InstallPath = installPath,
                    Name = GetString(game, "title") ?? appId,
                    Platform = HeroicPlatform.ItchIo
                });
            }

            Logger.Debug($"Found {result.Count} installed Itch.io games in Heroic.");
            return result;
        }

        public static List<HeroicInstalledGame> GetInstalledHumbleGames()
        {
            var installed = ReadJson("humble_bundle_installed", "config.json");
            var games = GetArray(installed, "installed");
            if (games == null)
            {
                Logger.Warn("Humble game data in Heroic not found.");
                return new List<HeroicInstalledGame>();
            }

            var titles = GetHumbleTitles();
            var result = new List<HeroicInstalledGame>();
            foreach (var game in games.OfType<JObject>())
            {
                var appId = GetString(game, "app_name");
                var installPath = GetString(game, "install_path");
                if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(installPath))
                {
                    continue;
                }

                titles.TryGetValue(appId, out var title);
                result.Add(new HeroicInstalledGame
                {
                    AppId = appId,
                    InstallPath = installPath,
                    Name = title ?? appId,
                    Platform = HeroicPlatform.Humble
                });
            }

            Logger.Debug($"Found {result.Count} installed Humble games in Heroic.");
            return result;
        }

        private static Dictionary<string, string> GetHumbleTitles()
        {
            var titles = new Dictionary<string, string>();
            AddTitles(titles, ReadJson("store_cache", "humble_bundle_items.json"), "items", "contentId");
            AddTitles(titles, ReadJson("store_cache", "humble_bundle_library.json"), "games", "app_name");
            return titles;
        }

        private static Dictionary<string, string> GetSteamTitles()
        {
            var titles = new Dictionary<string, string>();
            AddTitles(titles, ReadJson("store_cache", "steam_library.json"), "games", "app_name");
            return titles;
        }

        private static void AddTitles(Dictionary<string, string> titles, JToken root, string property,
            string idProperty)
        {
            var items = GetArray(root, property);
            if (items == null)
            {
                return;
            }

            foreach (var item in items.OfType<JObject>())
            {
                var appId = GetString(item, idProperty);
                var title = GetString(item, "title");
                if (!string.IsNullOrEmpty(appId) && !string.IsNullOrEmpty(title))
                {
                    titles[appId] = title;
                }
            }
        }

        private static JToken ReadJson(params string[] pathParts)
        {
            var path = WineBridgeSettings.HeroicDataPathLinux;
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            var fullPath = Path.Combine(new[] { path }.Concat(pathParts).ToArray());
            if (!File.Exists(fullPath))
            {
                return null;
            }

            try
            {
                return JToken.Parse(File.ReadAllText(fullPath));
            }
            catch (Exception e)
            {
                Logger.Warn(e, $"Failed to read Heroic data from \"{fullPath}\".");
                return null;
            }
        }

        private static JArray GetArray(JToken token, string property)
        {
            switch (token)
            {
                case null:
                    return null;
                case JArray array:
                    return array;
                default:
                    return token[property] as JArray;
            }
        }

        private static string GetString(JObject obj, string property)
        {
            if (obj == null)
            {
                return null;
            }

            var value = obj[property];

            switch (value?.Type)
            {
                case JTokenType.String:
                    return value.Value<string>();
                case JTokenType.Integer:
                    return value.Value<int>().ToString();
                case JTokenType.Float:
                    return value.Value<double>().ToString(CultureInfo.InvariantCulture);
                default:
                    return null;
            }
        }

        private static bool? GetBool(JObject obj, string property)
        {
            return obj?[property]?.Type == JTokenType.Boolean ? obj[property].Value<bool>() : (bool?)null;
        }
    }

    public class HeroicInstalledGogGames
    {
        [JsonProperty(PropertyName = "installed")]
        public List<HeroicInstalledGogGame> InstalledGames { get; set; }
    }

    public class HeroicInstalledGogGame
    {
        [JsonProperty(PropertyName = "appName")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "install_path")]
        public string InstallPath { get; set; }
    }

    public class HeroicLibraryGogGames
    {
        [JsonProperty(PropertyName = "games")] public List<HeroicLibraryGogGame> Games { get; set; }
    }

    public class HeroicLibraryGogGame
    {
        [JsonProperty(PropertyName = "app_name")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "title")] public string Name { get; set; }
    }


    public class HeroicInstalledAmazonGames : List<HeroicInstalledAmazonGame>
    {
    }

    public class HeroicInstalledAmazonGame
    {
        [JsonProperty(PropertyName = "id")] public string AppId { get; set; }

        [JsonProperty(PropertyName = "path")] public string InstallPath { get; set; }
    }

    public class HeroicLibraryAmazonGames : List<HeroicLibraryAmazonGame>
    {
    }

    public class HeroicLibraryAmazonGame
    {
        [JsonProperty(PropertyName = "product")]
        public HeroicLibraryAmazonProduct Product { get; set; }
    }

    public class HeroicLibraryAmazonProduct
    {
        [JsonProperty(PropertyName = "id")] public string AppId { get; set; }

        [JsonProperty(PropertyName = "title")] public string Name { get; set; }
    }

    public class HeroicInstalledEpicGames : Dictionary<string, HeroicInstalledEpicGame>
    {
    }

    public class HeroicInstalledEpicGame
    {
        [JsonProperty(PropertyName = "app_name")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "title")] public string Name { get; set; }

        [JsonProperty(PropertyName = "install_path")]
        public string InstallPath { get; set; }
    }

    public class HeroicInstalledCustomGames
    {
        [JsonProperty(PropertyName = "games")] public List<HeroicInstalledCustomGame> InstalledGames { get; set; }
    }

    public class HeroicInstalledCustomGame
    {
        [JsonProperty(PropertyName = "app_name")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "title")] public string Name { get; set; }

        [JsonProperty(PropertyName = "folder_name")]
        public string InstallPath { get; set; }
    }
}