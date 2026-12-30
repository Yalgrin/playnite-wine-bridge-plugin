using System;
using System.Collections.Generic;

namespace WineBridgePlugin.Integrations.Heroic
{
    public static class HeroicClient
    {
        public static List<HeroicInstalledGame> GetInstalledGames()
        {
            var result = new List<HeroicInstalledGame>();
            foreach (var platform in Enum.GetValues(typeof(HeroicPlatform)))
            {
                GetInstalledGames((HeroicPlatform)platform).ForEach(result.Add);
            }

            return result;
        }

        public static List<HeroicInstalledGame> GetInstalledGames(HeroicPlatform platform)
        {
            switch (platform)
            {
                case HeroicPlatform.Gog:
                    return HeroicLibraryClient.GetInstalledGogGames();
                case HeroicPlatform.Amazon:
                    return HeroicLibraryClient.GetInstallAmazonGames();
                case HeroicPlatform.Epic:
                    return HeroicLibraryClient.GetInstallEpicGames();
                case HeroicPlatform.Steam:
                    return HeroicLibraryClient.GetInstalledSteamGames();
                case HeroicPlatform.ItchIo:
                    return HeroicLibraryClient.GetInstalledItchIoGames();
                case HeroicPlatform.Humble:
                    return HeroicLibraryClient.GetInstalledHumbleGames();
                case HeroicPlatform.Custom:
                    return HeroicLibraryClient.GetInstallCustomGames();
                default:
                    return new List<HeroicInstalledGame>();
            }
        }
    }

    public class HeroicInstalledGame
    {
        public string AppId { get; set; }
        public string InstallPath { get; set; }
        public string Name { get; set; }
        public HeroicPlatform Platform { get; set; }
    }

    public enum HeroicPlatform
    {
        Gog,
        Amazon,
        Epic,
        Steam,
        ItchIo,
        Humble,
        Custom
    }
}