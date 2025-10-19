using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace GoRestFramework.Utils
{
    /// <summary>
    /// Utility class responsible for reading JSON-based test data.
    /// 
    /// In the Java version, this class was used with TestNG's @DataProvider to
    /// dynamically feed test data from files in the `testdata/` directory.
    /// 
    /// This C# version performs the same logic but returns a list of JsonNode objects,
    /// which can be used with NUnit’s [TestCaseSource] or xUnit’s [MemberData].
    /// 
    /// Example JSON file (CreateUserTests.json):
    /// {
    ///   "createUserPositive": [
    ///     { "name": "John", "gender":"male", "email":"a@b.com", "status":"active" }
    ///   ],
    ///   "createUserNegative": [
    ///     { "name":"", "gender":"", "email":"invalid", "status":"" }
    ///   ]
    /// }
    /// </summary>
    public static class JsonDataReader
    {
        /// <summary>
        /// Reads a JSON file from the `testdata` folder (must be copied to output directory),
        /// finds the array node corresponding to the given test method name,
        /// and returns the contained JSON objects as a list of JsonNodes.
        /// </summary>
        /// <param name="fileName">The JSON filename (e.g. "CreateUserTests.json")</param>
        /// <param name="testMethod">The test method key within the file (e.g. "createUserPositive")</param>
        /// <returns>A list of JsonNode objects representing test data entries</returns>
        public static IEnumerable<JsonNode> GetData(string fileName, string testMethod)
        {
            // Resolve path relative to assembly's directory
            var basePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var path = Path.Combine(basePath!, "testdata", fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Test data file not found: {path}");

            try
            {
                var json = File.ReadAllText(path);
                var root = JsonNode.Parse(json);

                var arrayNode = root?[testMethod]?.AsArray();
                if (arrayNode == null)
                    throw new InvalidOperationException($"No array node found for test method: {testMethod} in {fileName}");

                return arrayNode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to read test data file: {path}", ex);
            }
        }

        /// <summary>
        /// Helper to return data in a format that works with NUnit's [TestCaseSource].
        /// Each element is an object array containing one JsonNode.
        /// </summary>
        public static IEnumerable<object[]> GetDataAsObjects(string fileName, string testMethod)
        {
            return GetData(fileName, testMethod)
                .Select(node => new object[] { node });
        }
    }
}
