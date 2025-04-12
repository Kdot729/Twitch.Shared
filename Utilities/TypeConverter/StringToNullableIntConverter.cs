namespace Twitch.Shared.Utilities.TypeConverter
{
    public class StringToNullableIntConverter : StringToNullableNumberConverter<int>
    {
        public StringToNullableIntConverter()
            : base(
                str => (int.TryParse(str, out var val), val),
                (writer, val) => writer.WriteNumberValue(val))
        { }
    }
}