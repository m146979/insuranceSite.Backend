using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class GetDeveloperCorpsRequest : BaseExternalApiRequest<List<DeveloperCorpApiResponse>>, IRequest<List<DeveloperCorpApiResponse>>
{
    [UrlParam]
    public new int? CorpId { get; set; }

    public Func<DeveloperCorpApiResponse, bool>? CustomFilter { get; set; }
}

public class DeveloperCorpApiResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string NationalCode { get; set; } = null!;
    public short? IsActive { get; set; }
    public string WebSiteAddresses { get; set; } = null!;
    public short Type { get; set; }
}
