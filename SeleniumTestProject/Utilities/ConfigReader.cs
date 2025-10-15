using System.Text.Json;

namespace SeleniumTestProject.Utilities
{
    public class Config
    {
        public string BaseUrl { get; set; }
        public string Browser { get; set; }
        public int Timeout { get; set; }
    }

    public static class ConfigReader
    {
        public static Config LoadConfig()
        {
            // Get current directory where test is running
            var currentDirectory = Directory.GetCurrentDirectory();

            // Build the path to config.json
            var configPath = Path.Combine(currentDirectory, "config.json");

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException($"Config file not found at {configPath}");
            }

            var json = File.ReadAllText(configPath);
            return JsonSerializer.Deserialize<Config>(json);
        }
    }
}
