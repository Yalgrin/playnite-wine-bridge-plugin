using System;
using System.Linq;
using Playnite.SDK.Models;
using WineBridgePlugin.Models;
using WineBridgePlugin.Processes;
using WineBridgePlugin.Settings;
using WineBridgePlugin.Utils;

namespace WineBridgePlugin.Integrations.Heroic
{
    public static class HeroicProcessStarter
    {
        public static LinuxProcess Start(string command)
        {
            var strings = command?.Split('/');
            if (strings == null || strings.Length != 2)
            {
                throw new Exception("Heroic command is not in the expected format.");
            }

            return Start(strings[0], strings[1]);
        }

        private static LinuxProcess Start(string runner, string id)
        {
            var heroicPlatform = runner.ToHeroicPlatform();
            var installedGames = HeroicClient.GetInstalledGames(heroicPlatform);
            var installPath = installedGames.FirstOrDefault(g => g.AppId == id)?.InstallPath;

            if (installPath == null)
            {
                throw new Exception("Could not find game installation directory");
            }

            return Start(runner, CorrectId(id, heroicPlatform), installPath);
        }

        public static LinuxProcess Start(Game game, HeroicPlatform platform)
        {
            var matchingGame = HeroicGamesService.GetInstalledGame(game, platform);
            var platformId = matchingGame?.AppId ?? game.GameId;
            var gameInstallDirectory = matchingGame?.InstallPath;
            if (string.IsNullOrEmpty(gameInstallDirectory))
            {
                gameInstallDirectory = WineUtils.WindowsPathToLinux(game.InstallDirectory);
            }

            if (string.IsNullOrEmpty(gameInstallDirectory))
            {
                throw new Exception("Could not find game installation directory");
            }

            var process = Start(platform.ToHeroicRunner(), CorrectId(platformId, platform), gameInstallDirectory);
            return process;
        }

        private static LinuxProcess Start(string runner, string id, string installPath)
        {
            var executablePath = WineBridgeSettings.HeroicExecutablePathLinux;
            if (executablePath == null)
            {
                throw new Exception("Heroic installation path not set.");
            }

            var launchUri = $"heroic://launch?appName={Uri.EscapeDataString(id)}&runner={Uri.EscapeDataString(runner)}";
            return LinuxProcessStarter.Start(
                $"{executablePath} --no-gui \"{launchUri}\"",
                ProcessTrackingMode.Asynchronous,
                installPath.EscapeRegex());
        }

        private static string CorrectId(string id, HeroicPlatform platform)
        {
            if (platform == HeroicPlatform.ItchIo)
            {
                return "itchio-" + id;
            }

            return id;
        }
    }
}