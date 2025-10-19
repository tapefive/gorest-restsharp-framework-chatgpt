using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace gorest_restsharp_framework.Tests.TestConfig
{
    /// <summary>
    /// Responsible for loading and providing configuration values to the framework.
    /// 
    /// This C# version replaces the Java ConfigReader that used config.properties.
    /// It loads from `appsettings.json` (the .NET standard), while still supporting:
    ///   - Environment variables (highest priority)
    ///   - System environment variables
    ///   - Values in appsettings.json (default fallback)
    /// 
    /// Usage:
    ///     string baseUrl = ConfigReader.Get("Api:BaseUrl");
    ///     string token = ConfigReader.Get("Api:Token", "default-token");
    /// </summary>
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot _configuration;

        // Static constructor ensures config is loaded once for the whole test run
        static ConfigReader()
        {
            // Build the configuration from appsettings.json
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()  // allow overrides via env vars
                .Build();
        }

        /// <summary>
        /// Retrieves a configuration value by key.
        /// Priority:
        ///   1. .NET environment variables
        ///   2. appsettings.json value
        ///   3. Provided defaultValue (if any)
        /// </summary>
        /// <param name="key">The configuration key (supports nested JSON path like "Api:BaseUrl")</param>
        /// <param name="defaultValue">Optional fallback value</param>
        /// <returns>Configuration value as a string</returns>
        public static string Get(string key, string defaultValue = null)
        {
            // Try to fetch from environment variables first
            var envValue = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrEmpty(envValue))
                return envValue;

            // Otherwise, get from appsettings.json
            var value = _configuration[key];
            if (!string.IsNullOrEmpty(value))
                return value;

            // Fallback to default if nothing else found
            return defaultValue;
        }

        /// <summary>
        /// Retrieves a configuration value by key with no fallback.
        /// </summary>
        public static string Get(string key)
        {
            return Get(key, null);
        }
    }
}
