using Newtonsoft.Json;

namespace gorest_restsharp_framework.Tests.Models
{
    /// <summary>
    /// Represents a User entity used in API requests and responses.
    /// 
    /// This class is the C# equivalent of the Java `User` model.
    /// It maps directly to the JSON structure used by the GoRest API.
    /// 
    /// Example JSON:
    /// {
    ///   "name": "John Doe",
    ///   "gender": "male",
    ///   "email": "john@example.com",
    ///   "status": "active"
    /// }
    /// 
    /// The `JsonProperty` attributes ensure consistent serialization/deserialization
    /// with the API’s expected field names.
    /// </summary>
    public class User
    {
        /// <summary>
        /// The user's full name.
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// The user's gender (e.g., "male" or "female").
        /// </summary>
        [JsonProperty("gender", NullValueHandling = NullValueHandling.Ignore)]
        public string Gender { get; set; } = null!;

        /// <summary>
        /// The user's email address.
        /// </summary>
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; } = null!;

        /// <summary>
        /// The user's status (e.g., "active" or "inactive").
        /// </summary>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; } = null!;

        /// <summary>
        /// Default constructor required for JSON deserialization.
        /// </summary>
        public User() { }

        /// <summary>
        /// Convenience constructor for creating User instances in tests.
        /// </summary>
        public User(string name, string gender, string email, string status)
        {
            Name = name;
            Gender = gender;
            Email = email;
            Status = status;
        }
    }
}