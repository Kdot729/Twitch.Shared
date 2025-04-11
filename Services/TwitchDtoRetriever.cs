using Twitch.Shared.Utilities;

namespace Twitch.Shared.Services
{
    public class TwitchDtoRetriever(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient();

        public async Task<Dto> GetDtoAsync<Dto>(string internalApiUrl)
        {
            var response = await _httpClient.GetAsync(internalApiUrl);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Request to '{internalApiUrl}' failed with status code {response.StatusCode}.");

            var dto = await JsonSerializerUtility.DeserializeAsync<Dto>(response.Content);

            return dto ?? throw new InvalidOperationException($"Deserialization returned null for response from '{internalApiUrl}'.");
        }
    }
}
