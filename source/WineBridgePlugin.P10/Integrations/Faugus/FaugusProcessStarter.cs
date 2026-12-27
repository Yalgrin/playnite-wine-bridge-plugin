using System;
using WineBridgePlugin.Models;
using WineBridgePlugin.Processes;
using WineBridgePlugin.Settings;

namespace WineBridgePlugin.Integrations.Faugus
{
    public static class FaugusProcessStarter
    {
        public static LinuxProcess Start(string game)
        {
            var executablePath = WineBridgeSettings.FaugusExecutablePathLinux;
            if (executablePath == null)
            {
                throw new Exception("Faugus installation path not set.");
            }

            return LinuxProcessStarter.Start(
                $"{executablePath} --game {game}",
                ProcessTrackingMode.Synchronous);
        }
    }
}