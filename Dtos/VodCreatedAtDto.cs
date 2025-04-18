using System.Text.Json.Serialization;

namespace Twitch.Shared.Dtos
{
    public class VodCreatedAtDto
    {
        [JsonPropertyName("created_at")]
        public required DateTime CreatedAt { get; set; }
    }
}
