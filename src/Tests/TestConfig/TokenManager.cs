using System;

namespace gorest_restsharp_framework.Tests.TestConfig
{
    /// <summary>
    /// Handles retrieval and caching of the GoRest API authentication token.
    /// 
    /// This mirrors the Java version:
    ///   1. Tries the environment variable "GOREST_TOKEN"
    ///   2. Then system environment variable fallback (in .NET same as #1)
    ///   3. Finally, falls back to value from appsettings.json ("Api:Token" or "gorest.token")
    /// 
    /// Usage:
    ///     string token = TokenManager.GetToken();
    /// 
    /// In CI/CD or local environments, you can set an environment variable:
    ///     GOREST_TOKEN=your_api_token
    /// </summary>
    public static class TokenManager
    {
        /// <summary>
        /// Retrieves the current GoRest API token from environment variables or config.
        /// </summary>
        public static string GetToken()
        {
            // 1️⃣ Check environment variable first
            string token = Environment.GetEnvironmentVariable("GOREST_TOKEN");
            if (!string.IsNullOrEmpty(token))
                return token;

            // 2️⃣ (Optional) Check .NET environment again (identical in effect to System.getenv())
            // Included for conceptual parity with Java version
            token = Environment.GetEnvironmentVariable("GOREST_TOKEN", EnvironmentVariableTarget.Machine);
            if (!string.IsNullOrEmpty(token))
                return token;

            // 3️⃣ Fallback to appsettings.json
            token = ConfigReader.Get("Api:Token") ?? ConfigReader.Get("gorest.token");

            // 4️⃣ Optionally, you could throw if still missing
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("API token not found. Please set GOREST_TOKEN or define Api:Token in appsettings.json.");

            return token;
        }
    }
}