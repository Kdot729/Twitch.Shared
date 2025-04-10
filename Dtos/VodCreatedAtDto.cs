using System.Text.Json.Serialization;

namespace Twitch.Shared.Dtos
{
    public class VodCreatedAtDto
    {
        [JsonPropertyName("created_at")]
        public required string CreatedAt { get; set; }
    }
}
