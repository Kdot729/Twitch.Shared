using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;
using Twitch.Shared.DTOs;
using Twitch.Shared.Utilities;

namespace Twitch.Shared.Services
{
    public class TwitchAuthTokenRetriever(IHttpClientFactory httpClientFactory, IOptions<TwitchConfig> twitchConfig)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient();
        private readonly TwitchConfig _twitchConfig = twitchConfig.Value;

        public async Task<string> GetAccessTokenAsync()
        {
            var response = await _httpClient.GetAsync(_twitchConfig.AccessTokenEndpoint);
            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to retrieve access token.");

            var tokenResult = await JsonSerializerUtility.DeserializeAsync<AccessTokenDTO>(response.Content);

            return tokenResult?.AccessToken ?? throw new Exception("Access token not found in the response.");
        }
    }
}
