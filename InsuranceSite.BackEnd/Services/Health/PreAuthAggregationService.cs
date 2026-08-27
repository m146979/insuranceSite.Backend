using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;

using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;
using MapsterMapper;
using InsuranceSite.BackEnd.Common.Messages;

using Microsoft.Extensions.Logging;
using Serilog;

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;



namespace InsuranceSite.BackEnd.Services.Health
{
internal sealed class PreAuthCountAggregationService : IPreAuthCountAggregationService
{
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public PreAuthCountAggregationService(
            IMediator mediator,
            IMapper mapper)
        {
            ArgumentNullException.ThrowIfNull(mediator);
            _mediator = mediator;
            ArgumentNullException.ThrowIfNull(mapper);
            _mapper = mapper;
        }

    public async Task<List<PreAuthCountResponse>> AggregatePreAuthCountsAsync(PreAuthCountRequestDto requestDto, CancellationToken cancellationToken)
    {
        ValidateRequest(requestDto);

        int intervalType = requestDto.IntervalType!.Value;
        int intervalValue = requestDto.Interval!.Value;

        var adjustedFromTime = RoundToInterval(requestDto.FromCreateTime!.Value, intervalType, intervalValue);
        var adjustedToTime = RoundToInterval(requestDto.ToCreateTime!.Value, intervalType, intervalValue);

        var baseRequest = _mapper.Map<PreAuthCountRequest>(requestDto);
        baseRequest.FromCreateTime = adjustedFromTime;
        baseRequest.ToCreateTime = adjustedToTime!;

        var allResults = new ConcurrentBag<PreAuthCountResponse>();

        var tasks = requestDto.CorpList!.Select(corpId => ProcessCorpAsync(corpId, baseRequest, intervalType, intervalValue, allResults, cancellationToken))!;
        await Task.WhenAll(tasks).ConfigureAwait(false);

        Log.Information("Collected {Count} total responses across all CorpIds", allResults.Count);

        var aggregatedResponses = allResults
            .GroupBy(r => new { r.IntervalStartTime, r.IntervalEndTime })
            .Select(g => new PreAuthCountResponse
            {
                IntervalStartTime = g.Key.IntervalStartTime,
                IntervalEndTime = g.Key.IntervalEndTime,
                Count = g.Sum(r => r.Count)
            })
            .OrderBy(r => r.IntervalStartTime)
            .ToList();

        Log.Information("Aggregated into {Count} intervals", aggregatedResponses.Count);
        return aggregatedResponses;
    }

    private async Task ProcessCorpAsync(
    int corpId,
    PreAuthCountRequest baseRequest,
    int intervalType,
    int intervalValue,
    ConcurrentBag<PreAuthCountResponse> results,
    CancellationToken cancellationToken)
    {
        try
        {
            var request = new PreAuthCountRequest(baseRequest) { CorpId = corpId };

            var responses =
                await SendRequestAsync(request, cancellationToken).ConfigureAwait(false);

            if (responses != null && responses.Any())
            {
                foreach (var response in responses)
                {
                    if (response != null)
                    {
                        response.IntervalStartTime = RoundToInterval(response.IntervalStartTime, intervalType, intervalValue);
                        response.IntervalEndTime = RoundToInterval(response.IntervalEndTime, intervalType, intervalValue);
                        results.Add(response);
                    }
                }
                Log.Information("Added {Count} valid responses for CorpId {CorpId}", responses.Count, corpId);
            }
            else
            {
                Log.Warning("No valid responses received for CorpId {CorpId}", corpId);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error processing CorpId {CorpId}", corpId);
        }
    }
    private async Task<List<PreAuthCountResponse>> SendRequestAsync(PreAuthCountRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _mediator.Send<List<PreAuthCountResponse>>(request, cancellationToken).ConfigureAwait(false);

            // Explicitly check and handle possible deserialization issues
            if (response is List<PreAuthCountResponse> typedResponse)
            {
                return typedResponse.Where(r => r != null).ToList();
            }
            else
            {
                Log.Warning("Response was not of expected type for CorpId {CorpId}. Got {ActualType}",
                    request.CorpId, response?.GetType().Name ?? "null");
                return [];
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error processing request for CorpId {CorpId}", request.CorpId);
            return [];
        }
    }

    private static DateTime RoundToInterval(DateTime dt, int intervalType, int intervalValue)
    {
        return intervalType switch
        {
            0 => // Minutes
                new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour,
                    (dt.Minute / intervalValue) * intervalValue, 0,
                    dt.Kind),

            1 => // Hours
                new DateTime(dt.Year, dt.Month, dt.Day,
                    (dt.Hour / intervalValue) * intervalValue, 0, 0,
                    dt.Kind),

            2 => // Days
                new DateTime(dt.Year, dt.Month,
                    ((dt.Day - 1) / intervalValue) * intervalValue + 1, 0, 0, 0,
                    dt.Kind),

            _ => throw new ArgumentException(
                    string.Format(CultureInfo.InvariantCulture,CommonMessages.InvalidIntervalType, intervalType),
                    nameof(intervalType)
                    )

        };
    }

    private static void ValidateRequest(PreAuthCountRequestDto requestDto)
    {
        if (requestDto == null)
            throw new ArgumentNullException(nameof(requestDto));

        if (requestDto.CorpList == null || !requestDto.CorpList.Any())
            throw new ArgumentException(
                CommonMessages.CorpListCannotBeNullOrEmpty,
                nameof(requestDto)
            );

        if (!requestDto.FromCreateTime.HasValue)
            throw new ArgumentException(
                CommonMessages.FromCreateTimeMustBeSpecified,
                nameof(requestDto)
            );

        if (!requestDto.ToCreateTime.HasValue)
            throw new ArgumentException(
                CommonMessages.ToCreateTimeMustBeSpecified,
                nameof(requestDto)
            );

        if (!requestDto.Interval.HasValue)
            throw new ArgumentException(
                CommonMessages.IntervalMustBeSpecified,
                nameof(requestDto)
            );

        if (!requestDto.IntervalType.HasValue)
            throw new ArgumentException(
                CommonMessages.IntervalTypeMustBeSpecified,
                nameof(requestDto)
            );

        if (requestDto.FromCreateTime >= requestDto.ToCreateTime)
            throw new ArgumentException(CommonMessages.FromCreateTimeMustBeEarlierThanToCreateTime);

        if (requestDto.Interval.Value <= 0)
            throw new ArgumentException(
                CommonMessages.IntervalMustBePositiveNumber,
                nameof(requestDto)
            );

        if (requestDto.IntervalType.Value < 0 || requestDto.IntervalType.Value > 2)
            throw new ArgumentException(
                CommonMessages.IntervalTypeMustBeBetween0And2,
                nameof(requestDto)
            );
    }

    private static string GenerateCacheKey(PreAuthCountRequest request)
    {
        return $"PreAuthCount_{request.CorpId}_{request.FromCreateTime:yyyyMMddHHmmss}_{request.ToCreateTime:yyyyMMddHHmmss}" +
               $"_{request.Interval}_{request.IntervalType}" +
               $"_{request.IllnessTypeId ?? 0}_{request.Status ?? 0}_{request.ClientAppInfoId ?? 0}";
    }
}
}

