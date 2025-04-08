using System.Net.Http.Json;
using System.Text.Json;

namespace Twitch.Shared.Utilities
{
    public static class JsonSerializerUtility
    {
        public static async Task<Model> DeserializeAsync<Model>(HttpContent content)
        {
            return await content.ReadFromJsonAsync<Model>()
                ?? throw new Exception("Deserialization returned null.");
        }

        public static Task<Model> DeserializeAsync<Model>(string json)
        {
            var result = JsonSerializer.Deserialize<Model>(json);
            return Task.FromResult(result
                ?? throw new Exception("Deserialization returned null."));
        }
    }
}
