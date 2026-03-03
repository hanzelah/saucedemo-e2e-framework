using Microsoft.Extensions.Configuration;
using SeleniumFramework.Configurations;

namespace SeleniumFramework.Utilities;

/// <summary>
/// Loads appsettings.json into AppSettings for environment-driven execution.
/// </summary>
public static class ConfigLoader
{
    public static AppSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("Configurations/appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("Configurations/appsettings.Development.json", optional: true)
            .Build();

        var settings = new AppSettings();
        config.Bind(settings);
        return settings;
    }
}
