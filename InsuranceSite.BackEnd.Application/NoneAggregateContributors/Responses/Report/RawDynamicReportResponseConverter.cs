using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Report
{
    public sealed class RawDynamicReportResponseConverter : JsonConverter<RawDynamicReportResponse>
    {
        public override RawDynamicReportResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement.Clone();
            var result = new RawDynamicReportResponse { Root = root };

            var data = root.ValueKind == JsonValueKind.Array
                ? root
                : TryGetProperty(root, "value");

            if (data.ValueKind == JsonValueKind.Array)
                foreach (var row in DeserializeRows(data, options))
                    result.Data.Add(row);

            var count = TryGetProperty(root, "@odata.count");
            if (count.ValueKind == JsonValueKind.Number && count.TryGetInt32(out var value))
                result.Count = value;

            return result;
        }

        public override void Write(Utf8JsonWriter writer, RawDynamicReportResponse value, JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(writer);
            writer.WriteStartObject();
            writer.WritePropertyName("data");
            JsonSerializer.Serialize(writer, value.Data, options);

            if (value.Count.HasValue)
            {
                writer.WriteNumber("count", value.Count.Value);
            }

            writer.WriteEndObject();
        }

        private static JsonElement TryGetProperty(JsonElement element, string name)
        {
            if (element.ValueKind != JsonValueKind.Object)
                return default;

            return element.EnumerateObject()
                .Where(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Value)
                .FirstOrDefault();
        }

        private static List<Dictionary<string, JsonElement>> DeserializeRows(
            JsonElement element,
            JsonSerializerOptions options) =>
            JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(
                element.GetRawText(), options) ?? [];
    }

}