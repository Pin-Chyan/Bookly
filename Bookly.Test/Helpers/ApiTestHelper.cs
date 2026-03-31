using System.Net.Http.Headers;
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

        public static async Task AuthenticateAsync(HttpClient client, string email, string password)
        {
            var payload = Serialize(new { email, password });
            var response = await client.PostAsync("/api/auth/login", payload);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(body, JsonOptions);
            var token = result.GetProperty("token").GetString()!;

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
