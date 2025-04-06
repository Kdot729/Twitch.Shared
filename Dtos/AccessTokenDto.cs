using System.Text.Json.Serialization;

namespace Twitch.Shared.Dtos
{
    public class AccessTokenDTO
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }
    }
}
