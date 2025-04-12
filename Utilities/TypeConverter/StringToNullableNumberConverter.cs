using System.Text.Json;
using System.Text.Json.Serialization;

namespace Twitch.Shared.Utilities.TypeConverter
{
    public class StringToNullableNumberConverter<NumberPrecision>(Func<string, (bool, NumberPrecision)> parseFunc, Action<Utf8JsonWriter, NumberPrecision> writeFunc) : JsonConverter<NumberPrecision?> where NumberPrecision : struct
    {
        private readonly Func<string, (bool Success, NumberPrecision Value)> _parseFunc = parseFunc;
        private readonly Action<Utf8JsonWriter, NumberPrecision> _writeFunc = writeFunc;

        public override NumberPrecision? Read(ref Utf8JsonReader Utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
        {
            if (Utf8JsonReader.TokenType == JsonTokenType.String)
            {
                string? str = Utf8JsonReader.GetString();
                if (string.IsNullOrWhiteSpace(str))
                    return null;

                var (success, value) = _parseFunc(str);
                if (success) return value;

                throw new JsonException($"Invalid value for {typeof(NumberPrecision).Name}: {str}");
            }

            if (Utf8JsonReader.TokenType == JsonTokenType.Number)
            {
                if (typeof(NumberPrecision) == typeof(int)) return (NumberPrecision?)(object)Utf8JsonReader.GetInt32();

                if (typeof(NumberPrecision) == typeof(long)) return (NumberPrecision?)(object)Utf8JsonReader.GetInt64();

                if (typeof(NumberPrecision) == typeof(double)) return (NumberPrecision?)(object)Utf8JsonReader.GetDouble();

                throw new NotSupportedException($"Number type {typeof(NumberPrecision)} not supported.");
            }

            if (Utf8JsonReader.TokenType == JsonTokenType.Null)
                return null;

            throw new JsonException($"Unexpected token type: {Utf8JsonReader.TokenType}");
        }

        public override void Write(Utf8JsonWriter utf8JsonWriter, NumberPrecision? value, JsonSerializerOptions jsonSerializerOptions)
        {
            if (value.HasValue)
            {
                _writeFunc(utf8JsonWriter, value.Value);
            }
            else
            {
                utf8JsonWriter.WriteNullValue();
            }
        }
    }
}
