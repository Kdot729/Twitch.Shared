using System.Text.Json.Serialization;
using Twitch.Shared.Entities;
using Twitch.Shared.Interfaces;

namespace Twitch.Shared.Dtos
{
    public class VodSegmentDto : PlaybackSegmentEntity, IHasClipId
    {
        [JsonPropertyName("clip_id")]
        public required string ClipId { get; set; }
    }
}
