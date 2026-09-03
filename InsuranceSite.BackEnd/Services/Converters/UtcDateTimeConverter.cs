using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;



namespace InsuranceSite.BackEnd.Services.Converters
{
    internal sealed class UtcDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? dateString = reader.GetString();
            if (string.IsNullOrEmpty(dateString))
                return null;

            return DateTime.Parse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(writer);
            if (value.HasValue)
                writer.WriteStringValue(value.Value.ToString("O", CultureInfo.InvariantCulture));
            else
                writer.WriteNullValue();
        }
    }
}
