using System.Text.Json.Serialization;
using Twitch.Shared.Interfaces;

namespace Twitch.Shared.Dtos
{
    public class VodCreatedAtDto
    {
       [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
