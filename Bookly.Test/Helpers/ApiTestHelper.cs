using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bookly.Test.Helpers
{
    public static class ApiTestHelper
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static StringContent Serialize<T>(T dto) =>
            new(JsonSerializer.Serialize(dto, JsonOptions), Encoding.UTF8, "application/json");

        public static async Task<T> Deserialize<T>(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(body, JsonOptions)!;
        }
    }
}
