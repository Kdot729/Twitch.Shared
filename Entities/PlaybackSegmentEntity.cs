using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using Twitch.Shared.Utilities.TypeConverter;

namespace Twitch.Shared.Entities
{
    public class PlaybackSegmentEntity
    {
        [JsonConverter(typeof(StringToNullableLongConverter))]
        [BsonElement("video_id")]
        [JsonPropertyName("video_id")]
        public long? VideoId { get; set; }

        [BsonElement("title")]
        [JsonPropertyName("title")]
        public required string Title { get; set; }

        [BsonElement("duration")]
        [JsonPropertyName("duration")]
        public double Duration { get; set; }

        [JsonConverter(typeof(StringToNullableIntConverter))]
        [BsonElement("vod_offset")]
        [JsonPropertyName("vod_offset")]
        public int? VodOffset { get; set; }
    }
}
