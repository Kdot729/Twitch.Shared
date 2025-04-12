namespace Twitch.Shared.Utilities.TypeConverter
{
    public class StringToNullableLongConverter : StringToNullableNumberConverter<long>
    {
        public StringToNullableLongConverter()
            : base(
                str => (long.TryParse(str, out var val), val),
                (writer, val) => writer.WriteNumberValue(val))
        { }
    }
}
