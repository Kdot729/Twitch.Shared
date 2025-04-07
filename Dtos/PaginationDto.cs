using System.Text.Json.Serialization;

namespace Twitch.Shared.Dtos
{
    public class PaginationDto
    {
        [JsonPropertyName("cursor")]
        public string? Cursor { get; set; }
    }
}
