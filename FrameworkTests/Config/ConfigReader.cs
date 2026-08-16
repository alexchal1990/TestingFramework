
using Microsoft.Extensions.Configuration;

namespace FrameworkTests.Config
{
    public static class ConfigReader
    {
        private static IConfigurationRoot _config;
    

   static ConfigReader()
    {       //var basePath = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.FullName;
            _config = new ConfigurationBuilder()
                //.SetBasePath(basePath)
                .AddJsonFile("settings.json",optional : false,reloadOnChange: true)
                .Build();
    }

    public static string Get(string key)
        {
            return _config[key];
        }
}
}

