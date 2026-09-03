using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Report;

using System.Text.Json;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Application
{
    public class RawDynamicReportResponseConverterTests
    {
        private readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new RawDynamicReportResponseConverter() }
        };

        [Fact]
        public void Read_ObjectWithValueArrayAndCount_PopulatesDataAndCount()
        {
            var json = """{"value":[{"id":1,"name":"a"},{"id":2,"name":"b"}],"@odata.count":42}""";

            var result = JsonSerializer.Deserialize<RawDynamicReportResponse>(json, _options);

            Assert.NotNull(result);
            Assert.Equal(2, result!.Data.Count);
            Assert.Equal(42, result.Count);
        }

        [Fact]
        public void Read_RootArray_PopulatesData()
        {
            var json = """[{"id":1},{"id":2},{"id":3}]""";

            var result = JsonSerializer.Deserialize<RawDynamicReportResponse>(json, _options);

            Assert.NotNull(result);
            Assert.Equal(3, result!.Data.Count);
            Assert.Null(result.Count);
        }

        [Fact]
        public void Read_ObjectWithoutValue_ProducesEmptyData()
        {
            var json = """{"other":"stuff"}""";

            var result = JsonSerializer.Deserialize<RawDynamicReportResponse>(json, _options);

            Assert.NotNull(result);
            Assert.Empty(result!.Data);
            Assert.Null(result.Count);
        }

        [Fact]
        public void Write_WithCount_RoundTrips()
        {
            var response = new RawDynamicReportResponse();
            response.Data.Add(new Dictionary<string, JsonElement> { ["id"] = JsonDocument.Parse("7").RootElement.Clone() });
            response.Data.Add(new Dictionary<string, JsonElement> { ["id"] = JsonDocument.Parse("8").RootElement.Clone() });
            response.Count = 2;

            var json = JsonSerializer.Serialize(response, _options);

            var parsed = JsonDocument.Parse(json).RootElement;
            Assert.Equal(2, parsed.GetProperty("data").GetArrayLength());
            Assert.Equal(2, parsed.GetProperty("count").GetInt32());
        }

        [Fact]
        public void Write_WithoutCount_OmitsCountProperty()
        {
            var response = new RawDynamicReportResponse();

            var json = JsonSerializer.Serialize(response, _options);

            var parsed = JsonDocument.Parse(json).RootElement;
            Assert.False(parsed.TryGetProperty("count", out _));
        }

        [Fact]
        public void Write_NullResponse_Throws()
        {
            var converter = new RawDynamicReportResponseConverter();
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            Assert.Throws<ArgumentNullException>(() => converter.Write(writer, null!, _options));
        }

        [Fact]
        public void Read_OdataCountNonNumber_IsIgnored()
        {
            var json = """{"value":[],"@odata.count":"not-a-number"}""";

            var result = JsonSerializer.Deserialize<RawDynamicReportResponse>(json, _options);

            Assert.NotNull(result);
            Assert.Null(result!.Count);
        }
    }
}
