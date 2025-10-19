using System.Threading.Tasks;
using gorest_restsharp_framework.Tests.TestConfig;
using RestSharp;

namespace gorest_restsharp_framework.Tests.Request
{
    /// <summary>
    /// Factory responsible for building and executing HTTP requests.
    /// 
    /// This class replaces the Java RequestSpecFactory that used java.net.http.HttpClient.
    /// It provides consistent methods for GET/POST (with or without authentication)
    /// and returns a lightweight wrapper containing status code and body content.
    /// 
    /// Under the hood, it uses RestSharp, which offers clean async request/response handling.
    /// </summary>
    public static class RequestSpecFactory
    {
        // Base URL for all requests (loaded from config)
        private static readonly string BaseUrl = ConfigReader.Get("Api:BaseUrl");

        // Shared RestSharp client
        private static readonly RestClient Client = new(new RestClientOptions(BaseUrl)
        {
            ThrowOnAnyError = false,
            MaxTimeout = 10000 // 10 seconds
        });

        /// <summary>
        /// Lightweight wrapper for HTTP responses — similar to Java's HttpResponseWrapper.
        /// </summary>
        public class HttpResponseWrapper
        {
            public int StatusCode { get; }
            public string Body { get; }

            public HttpResponseWrapper(int statusCode, string body)
            {
                StatusCode = statusCode;
                Body = body;
            }
        }

        /// <summary>
        /// Sends a POST request to the specified endpoint with optional Bearer token.
        /// </summary>
        /// <param name="endpoint">API endpoint (relative path, e.g. "/users")</param>
        /// <param name="body">JSON request body</param>
        /// <param name="token">Bearer token (optional)</param>
        public static async Task<HttpResponseWrapper> PostAsync(string endpoint, string body, string token = null!)
        {
            var request = new RestRequest(endpoint, Method.Post)
                .AddHeader("Content-Type", "application/json")
                .AddHeader("Accept", "application/json")
                .AddStringBody(body, DataFormat.Json);

            if (!string.IsNullOrWhiteSpace(token))
                request.AddHeader("Authorization", $"Bearer {token}");

            var response = await Client.ExecuteAsync(request).ConfigureAwait(false);
            return new HttpResponseWrapper((int)response.StatusCode, response.Content!);
        }

        /// <summary>
        /// Sends a GET request to the specified endpoint with optional Bearer token.
        /// </summary>
        public static async Task<HttpResponseWrapper> GetAsync(string endpoint, string token = null!)
        {
            var request = new RestRequest(endpoint, Method.Get)
                .AddHeader("Accept", "application/json");

            if (!string.IsNullOrWhiteSpace(token))
                request.AddHeader("Authorization", $"Bearer {token}");

            var response = await Client.ExecuteAsync(request).ConfigureAwait(false);
            return new HttpResponseWrapper((int)response.StatusCode, response.Content!);
        }

        /// <summary>
        /// Sends a POST request without authentication header.
        /// </summary>
        public static Task<HttpResponseWrapper> PostWithoutAuthAsync(string endpoint, string body)
            => PostAsync(endpoint, body, null!);

        /// <summary>
        /// Sends a GET request without authentication header.
        /// </summary>
        public static Task<HttpResponseWrapper> GetWithoutAuthAsync(string endpoint)
            => GetAsync(endpoint, null!);
    }
}
