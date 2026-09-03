using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;


namespace InsuranceSite.BackEnd.Services.Health
{
    internal interface IPreAuthCountAggregationService
    {
        Task<List<PreAuthCountResponse>> AggregatePreAuthCountsAsync(PreAuthCountRequestDto requestDto, CancellationToken cancellationToken);
    }
}
