
using Microsoft.Extensions.Configuration;

namespace FrameworkTests.Config
{
    public static class ConfigReader
    {
        private static IConfigurationRoot _config;
    

   static ConfigReader()
    {
            _config = new ConfigurationBuilder()
                .AddJsonFile("settings.json")
                .Build();
    }

    public static string Get(string key)
        {
            return _config[key];
        }
}
}

