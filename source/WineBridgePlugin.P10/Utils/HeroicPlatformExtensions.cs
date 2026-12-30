using WineBridgePlugin.Integrations.Heroic;

namespace WineBridgePlugin.Utils
{
    public static class HeroicPlatformExtensions
    {
        public static HeroicPlatform ToHeroicPlatform(this string runner)
        {
            switch (runner)
            {
                case "gog":
                    return HeroicPlatform.Gog;
                case "nile":
                    return HeroicPlatform.Amazon;
                case "legendary":
                    return HeroicPlatform.Epic;
                case "steam":
                    return HeroicPlatform.Steam;
                case "itchio":
                    return HeroicPlatform.ItchIo;
                case "humble-bundle":
                    return HeroicPlatform.Humble;
                default:
                    return HeroicPlatform.Custom;
            }
        }

        public static string ToHeroicRunner(this HeroicPlatform platform)
        {
            switch (platform)
            {
                case HeroicPlatform.Gog:
                    return "gog";
                case HeroicPlatform.Amazon:
                    return "nile";
                case HeroicPlatform.Epic:
                    return "legendary";
                case HeroicPlatform.Steam:
                    return "steam";
                case HeroicPlatform.ItchIo:
                    return "itchio";
                case HeroicPlatform.Humble:
                    return "humble-bundle";
                case HeroicPlatform.Custom:
                default:
                    return "sideload";
            }
        }
    }
}