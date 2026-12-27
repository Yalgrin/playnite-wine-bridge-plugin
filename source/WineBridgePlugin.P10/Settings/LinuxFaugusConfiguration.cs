namespace WineBridgePlugin.Settings
{
    public class LinuxFaugusConfiguration
    {
        public string Type { get; set; }
        public string ExecutablePath { get; set; }
        public string DataPath { get; set; }

        public override string ToString()
        {
            return
                $"{nameof(Type)}: {Type}, {nameof(ExecutablePath)}: {ExecutablePath}, {nameof(DataPath)}: {DataPath}";
        }
    }
}