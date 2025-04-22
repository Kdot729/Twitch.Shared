using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Twitch.Shared.Utilities
{
    public class NullableStructSerializer<Type> : SerializerBase<Type?> where Type : struct
    {
        private readonly IBsonSerializer<Type> _iBsonSerializer =
            BsonSerializer.LookupSerializer<Type>();

        public override Type? Deserialize(BsonDeserializationContext bsonDeserializationContext,
        BsonDeserializationArgs bsonDeserializationArgs)
        {
            if (bsonDeserializationContext.Reader.GetCurrentBsonType() == BsonType.Null)
            {
                bsonDeserializationContext.Reader.ReadNull();
                return null;
            }
            return _iBsonSerializer.Deserialize(bsonDeserializationContext, bsonDeserializationArgs);
        }

        public override void Serialize(BsonSerializationContext bsonSerializationContext,BsonSerializationArgs bsonSerializationArgs, Type? value)
        {
            if (value.HasValue)
            {
                _iBsonSerializer.Serialize(bsonSerializationContext, bsonSerializationArgs, value.Value);
            }

            else
            {
                bsonSerializationContext.Writer.WriteNull();
            }
        }
    }
}
