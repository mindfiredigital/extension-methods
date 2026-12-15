using Extension.Methods;
using Xunit;

namespace Extensions.UnitTest
{
    public class JsonExtensionsTests
    {
        [Theory]
        [InlineData("password")]
        [InlineData("accessToken")]
        [InlineData("refreshToken")]
        [InlineData("ssn")]
        [InlineData("CardNumber")]
        [InlineData("Card_Number")]
        [InlineData("client_secret")]
        [InlineData("access_token")]
        [InlineData("refresh_token")]
        [InlineData("clientSecret")]
        [InlineData("apiKey")]
        [InlineData("api_key")]
        [InlineData("cvv")]
        [InlineData("cvc")]
        public void MaskSensitiveJson_SensitiveKeys_ShouldPass(string key)
        {
            string data = $"{{\"{key}\":\"SensitiveValue\"}}";
            string expected = $"{{\"{key}\":\"****\"}}";

            Assert.Equal(expected, data.MaskSensitiveJson());
        }

        [Theory]
        // Empty JSON object
        [InlineData("{}", "{}")]
        // Empty JSON array
        [InlineData("[]", "[]")]
        // Null JSON literal
        [InlineData("null", "null")]
        // Null input
        [InlineData(null, null)]
        // Whitespace input
        [InlineData("   ", "\"***\"")]
        // Invalid JSON
        [InlineData("Invalid JSON", "\"***\"")]
        // Nested JSON object
        [InlineData(
        "{\"user\":{\"password\":\"abc123\"}}",
        "{\"user\":{\"password\":\"***\"}}")]
        public void MaskSensitiveJson_ShouldPass(string data, string expected)
        {
            Assert.Equal(expected, data.MaskSensitiveJson());
        }

    }
}