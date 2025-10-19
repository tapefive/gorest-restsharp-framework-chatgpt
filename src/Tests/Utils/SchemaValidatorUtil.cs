using System;
using System.Threading.Tasks;
using NJsonSchema;

namespace gorest_restsharp_framework.Tests.Utils
{
    /// <summary>
    /// Utility class to validate JSON response strings against a JSON schema.
    /// Mirrors the functionality of the Java SchemaValidatorUtil.
    /// </summary>
    public static class SchemaValidatorUtil
    {
        /// <summary>
        /// Validate a JSON string against a schema file from the resources folder.
        /// Throws an exception if validation fails.
        /// </summary>
        /// <param name="responseBody">The JSON response string.</param>
        /// <param name="schemaPath">Path to the schema file, relative to output directory.</param>
        public static async Task ValidateAsync(string responseBody, string schemaPath)
        {
            try
            {
                // Load schema from file
                var schema = await JsonSchema.FromFileAsync(schemaPath);

                // Validate the response
                var errors = schema.Validate(responseBody);

                if (errors.Count > 0)
                {
                    throw new Exception(
                        "JSON schema validation failed: " +
                        string.Join(Environment.NewLine, errors)
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"JSON Schema validation failed for '{schemaPath}'", ex);
            }
        }
    }
}