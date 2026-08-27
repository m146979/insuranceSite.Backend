using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class AddCorpToClientAppRequest : BaseExternalApiRequest<List<AddCorpToClientAppApiResponse>>, IRequest<List<AddCorpToClientAppApiResponse>>
{
    [BodyParam]
    public int ClientAppInfoId { get; set; }

    [BodyParam]
    public new int CorpId { get; set; }
}

public class AddCorpToClientAppApiResponse
{
    public int ConsumerCorp { get; set; }
}
