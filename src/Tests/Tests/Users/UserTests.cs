using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Allure.NUnit;
using gorest_restsharp_framework.Tests.Base;
using gorest_restsharp_framework.Tests.Models;
using gorest_restsharp_framework.Tests.Request;
using gorest_restsharp_framework.Tests.Utils;
using Newtonsoft.Json;

using NUnit.Framework;

namespace gorest_restsharp_framework.Tests.Tests.Users
{
    /// <summary>
    /// Tests for GoRest Users API endpoints.
    /// Includes positive and negative test cases for creating and retrieving users.
    /// </summary>
    [AllureNUnit]
    [TestFixture]
    public class UsersTests : BaseTest
    {
        /// <summary>
        /// Positive test: create a new user with valid data.
        /// </summary>
        [Test]
        [Description("Positive test: create a new user with valid data")]
        public async Task TestCreateUserPositive()
        {
            string uniqueEmail = $"test+{Guid.NewGuid()}@test.com";

            var requestBody = new User(
                name: "Test Person",
                gender: "male",
                email: uniqueEmail,
                status: "active"
            );

            var response = await RequestSpecFactory.PostAsync("/public/v2/users",
                JsonConvert.SerializeObject(requestBody), Token);

            Assert.That(response.StatusCode, Is.EqualTo(201), "Expected HTTP 201 Created");
            Assert.That(response.Body, Does.Contain("Test Person"), "Response does not contain expected name");

            // Validate response JSON against schema
            await SchemaValidatorUtil.ValidateAsync(response.Body, "schemas/create_user_schema.json");
        }

        /// <summary>
        /// Negative test: attempt to create a user with invalid email.
        /// </summary>
        [Test]
        [Description("Negative test: attempt to create a user with invalid email")]
        public async Task TestCreateUserNegativeInvalidEmail()
        {
            var requestBody = new User(
                name: "Test Person",
                gender: "male",
                email: "invalid-email",
                status: "active"
            );

            var response = await RequestSpecFactory.PostAsync("/public/v2/users",
                JsonConvert.SerializeObject(requestBody), Token);

            Assert.That(response.StatusCode, Is.EqualTo(422), "Expected HTTP 422 Unprocessable Entity");
        }

        /// <summary>
        /// Positive test: retrieve an existing user by ID.
        /// </summary>
        [Test]
        [Description("Positive test: retrieve an existing user by ID")]
        public async Task TestGetUserPositive()
        {
            string uniqueEmail = $"test+{Guid.NewGuid()}@test.com";

            var requestBody = new User(
                name: "GetUser",
                gender: "male",
                email: uniqueEmail,
                status: "active"
            );

            // Create user first
            var createResponse = await RequestSpecFactory.PostAsync("/public/v2/users",
                JsonConvert.SerializeObject(requestBody), Token);

            Assert.That(createResponse.StatusCode, Is.EqualTo(201));

            // Extract user ID from JSON response
            var match = Regex.Match(createResponse.Body, "\"id\":(\\d+)");
            string userId = match.Groups[1].Value;

            // Get user by ID
            var getResponse = await RequestSpecFactory.GetAsync($"/public/v2/users/{userId}", Token);

            Assert.That(getResponse.StatusCode, Is.EqualTo(200));
            Assert.That(getResponse.Body, Does.Contain("GetUser"));

            // Validate response schema
            await SchemaValidatorUtil.ValidateAsync(getResponse.Body, "schemas/get_user_schema.json");
        }

        /// <summary>
        /// Negative test: retrieve a non-existing user should return 404.
        /// </summary>
        [Test]
        [Description("Negative test: retrieve a non-existing user should return 404")]
        public async Task TestGetUserNegativeNotFound()
        {
            string nonExistentUserId = "99999999";

            var response = await RequestSpecFactory.GetAsync($"/public/v2/users/{nonExistentUserId}", Token);

            Assert.That(response.StatusCode, Is.EqualTo(404));
        }
    }
}
