using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.IO;
using System.Text;
using Allure.Commons;

namespace gorest_restsharp_framework.Tests.Base
{
    /// <summary>
    /// Abstract base class for all API test classes.
    /// 
    /// Provides shared setup logic, including:
    /// - Initializing the authorization token for API requests
    /// - Automatically attaching response bodies to Allure for failed tests
    /// - Configuring Allure results to a fixed folder in the project root
    /// 
    /// All test classes should inherit from this base class.
    /// </summary>
    public abstract class BaseTest
    {
        /// <summary>
        /// Authorization token used for authenticated GoRest API requests.
        /// </summary>
        protected string Token { get; private set; } = null!;

        /// <summary>
        /// Runs once before any tests in a derived class execute.
        /// Equivalent to TestNG's @BeforeClass.
        /// </summary>
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            // ⚙️ For local testing, you can hardcode a token here.
            // In CI/CD, use TokenManager.GetToken() to dynamically load it.
            Token = "019ae822a5fcdaa779e7cf2b885f5d700475e4542516c1ffd03993734c88e39b";
            
            // Define your custom results path (relative or absolute)
            var projectRoot = Directory.GetParent(TestContext.CurrentContext.WorkDirectory)
                ?.Parent?.Parent?.FullName;
            var resultsDirectory = Path.Combine(projectRoot!, "allure-results");
            
            // Ensure directory exists
            Directory.CreateDirectory(resultsDirectory);
            
            // ✅ This is the key line
            Environment.SetEnvironmentVariable("ALLURE_CONFIG", resultsDirectory);

            TestContext.Progress.WriteLine($"[Allure] Results directory set via env var: {resultsDirectory}");
        }
        
        /// <summary>
        /// Attaches a string as a JSON attachment to the Allure report.
        /// </summary>
        /// <param name="body">The JSON content to attach.</param>
        /// <param name="name">The name of the attachment in Allure.</param>

        protected void AttachResponse(string body, string name)
        {
            // Create an attachment directly to the current test
            AllureLifecycle.Instance.AddAttachment(
                name,                     // Attachment name
                "application/json",        // MIME type
                Encoding.UTF8.GetBytes(body), // Data as byte array
                ".json"                    // File extension (optional)
            );
        }

        /// <summary>
        /// Runs after each test finishes.
        /// Attaches the API response body to Allure if the test failed.
        /// </summary>
        [TearDown]
        public void AfterEachTest()
        {
            var context = TestContext.CurrentContext;

            // Only attach response if the test failed
            if (context.Result.Outcome.Status == TestStatus.Failed)
            {
                var responseBody = context.Test.Properties.Get("responseBody") as string;
                if (!string.IsNullOrEmpty(responseBody))
                {
                    AttachResponse(responseBody, "Response body");
                }
            }
        }

        

    }
}
