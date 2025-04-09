namespace Twitch.Shared.Utilities
{
    public class HttpResponseReader(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<string> SendAndReadAsync(HttpRequestMessage request)
        {
            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Request failed with status {response.StatusCode}: {content}");
            }

            return content;
        }
    }
}