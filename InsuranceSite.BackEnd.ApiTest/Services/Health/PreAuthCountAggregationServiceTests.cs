using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;
using InsuranceSite.BackEnd.Services.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;

using MapsterMapper;

using MediatR;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Services.Health
{
    public class PreAuthCountAggregationServiceTests
    {
        private readonly Mock<IMediator> _mediator = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly PreAuthCountAggregationService _sut;

        public PreAuthCountAggregationServiceTests()
        {
            _sut = new PreAuthCountAggregationService(_mediator.Object, _mapper.Object);
        }

        private static PreAuthCountRequestDto CreateValidDto() => new()
        {
            FromCreateTime = new DateTime(2026, 1, 1, 10, 7, 0),
            ToCreateTime = new DateTime(2026, 1, 1, 12, 0, 0),
            Interval = 15,
            IntervalType = 0
        };

        private void SetupMapper(PreAuthCountRequestDto dto) =>
            _mapper.Setup(m => m.Map<PreAuthCountRequest>(dto)).Returns(new PreAuthCountRequest());

        private void SetupMediator(params List<PreAuthCountResponse>[] responsesPerCall)
        {
            var call = 0;
            _mediator
                .Setup(m => m.Send<List<PreAuthCountResponse>>(It.IsAny<PreAuthCountRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => call < responsesPerCall.Length ? responsesPerCall[call++] : []);
        }

        [Fact]
        public async Task Aggregate_NullCorpList_Throws()
        {
            var dto = CreateValidDto();
            dto.CorpList.Clear();
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_MissingFromCreateTime_Throws()
        {
            var dto = CreateValidDto();
            dto.FromCreateTime = null;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_MissingToCreateTime_Throws()
        {
            var dto = CreateValidDto();
            dto.ToCreateTime = null;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_MissingInterval_Throws()
        {
            var dto = CreateValidDto();
            dto.Interval = null;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_MissingIntervalType_Throws()
        {
            var dto = CreateValidDto();
            dto.IntervalType = null;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_FromAfterTo_Throws()
        {
            var dto = CreateValidDto();
            dto.FromCreateTime = dto.ToCreateTime!.Value.AddMinutes(1);
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task Aggregate_NonPositiveInterval_Throws(int interval)
        {
            var dto = CreateValidDto();
            dto.Interval = interval;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Theory]
        [InlineData(3)]
        [InlineData(255)]
        public async Task Aggregate_InvalidIntervalType_Throws(byte intervalType)
        {
            var dto = CreateValidDto();
            dto.IntervalType = intervalType;
            await Assert.ThrowsAsync<ArgumentException>(() => _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task Aggregate_MinuteInterval_RoundsAndAggregates()
        {
            var dto = CreateValidDto();
            dto.CorpList.Add(1);
            dto.CorpList.Add(2);
            SetupMapper(dto);
            SetupMediator(
                [new PreAuthCountResponse { IntervalStartTime = new DateTime(2026, 1, 1, 10, 3, 0), IntervalEndTime = new DateTime(2026, 1, 1, 10, 9, 0), Count = 2 }],
                [new PreAuthCountResponse { IntervalStartTime = new DateTime(2026, 1, 1, 10, 5, 0), IntervalEndTime = new DateTime(2026, 1, 1, 10, 11, 0), Count = 3 }]);

            var result = await _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            var interval = Assert.Single(result);
            Assert.Equal(new DateTime(2026, 1, 1, 10, 0, 0), interval.IntervalStartTime);
            Assert.Equal(new DateTime(2026, 1, 1, 10, 0, 0), interval.IntervalEndTime);
            Assert.Equal(5, interval.Count);
        }

        [Fact]
        public async Task Aggregate_HourInterval_RoundsToHour()
        {
            var dto = CreateValidDto();
            dto.IntervalType = 1;
            dto.Interval = 2;
            dto.CorpList.Add(1);
            SetupMapper(dto);
            SetupMediator([new PreAuthCountResponse { IntervalStartTime = new DateTime(2026, 1, 1, 11, 30, 0), IntervalEndTime = new DateTime(2026, 1, 1, 12, 30, 0), Count = 7 }]);

            var result = await _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Equal(new DateTime(2026, 1, 1, 10, 0, 0), Assert.Single(result).IntervalStartTime);
        }

        [Fact]
        public async Task Aggregate_DayInterval_RoundsToDay()
        {
            var dto = CreateValidDto();
            dto.IntervalType = 2;
            dto.Interval = 5;
            dto.CorpList.Add(1);
            SetupMapper(dto);
            SetupMediator([new PreAuthCountResponse { IntervalStartTime = new DateTime(2026, 1, 4, 0, 0, 0), IntervalEndTime = new DateTime(2026, 1, 6, 0, 0, 0), Count = 9 }]);

            var result = await _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0), Assert.Single(result).IntervalStartTime);
        }

        [Fact]
        public async Task Aggregate_MediatorThrows_ProducesEmptyResult()
        {
            var dto = CreateValidDto();
            dto.CorpList.Add(1);
            SetupMapper(dto);
            _mediator
                .Setup(m => m.Send<List<PreAuthCountResponse>>(It.IsAny<PreAuthCountRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("upstream down"));

            var result = await _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task Aggregate_EmptyCorpResponses_ProducesEmptyResult()
        {
            var dto = CreateValidDto();
            dto.CorpList.Add(1);
            SetupMapper(dto);
            SetupMediator();

            var result = await _sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public void Ctor_NullMediator_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new PreAuthCountAggregationService(null!, _mapper.Object));
        }

        [Fact]
        public void Ctor_NullMapper_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new PreAuthCountAggregationService(_mediator.Object, null!));
        }
    }
}
