using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class GetClientAppByIdRequest : BaseExternalApiRequest<ClientAppApiResponse>, IRequest<ClientAppApiResponse>
{
    [UrlParam]
    public int ClientAppId { get; set; }
}

public class ClientAppApiResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Title { get; set; } = null!;
    public int DeveloperCorpId { get; set; }
    public string DeveloperCorpName { get; set; } = null!;
}
