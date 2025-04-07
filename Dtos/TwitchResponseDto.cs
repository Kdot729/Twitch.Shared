using System.Text.Json.Serialization;

namespace Twitch.Shared.Dtos
{
    public class TwitchResponseDto<Dto>
    {
        [JsonPropertyName("data")]
        public required List<Dto> Data { get; set; }

        [JsonPropertyName("pagination")]
        public required PaginationDto Pagination { get; set; }
    }
}
