using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;
using Twitch.Shared.Services;

namespace Twitch.Shared.Utilities
{
    public class TwitchRequestBuilder(IOptions<TwitchConfig> twitchConfig, TwitchAuthTokenRetriever twitchAuthTokenRetriever)
    {
        private readonly TwitchConfig _twitchConfig = twitchConfig.Value;
        private readonly TwitchAuthTokenRetriever _twitchAuthTokenRetriever = twitchAuthTokenRetriever;


        public async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string relativeUrl)
        {
            var token = await _twitchAuthTokenRetriever.GetAccessTokenAsync();
            var request = new HttpRequestMessage(method, $"{_twitchConfig.TwitchApiBaseUrl}/{relativeUrl}");
            request.Headers.Add("Client-Id", _twitchConfig.ClientId);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return request;
        }
    }
}
