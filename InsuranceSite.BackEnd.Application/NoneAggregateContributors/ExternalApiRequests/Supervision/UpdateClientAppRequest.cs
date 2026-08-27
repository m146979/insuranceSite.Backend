using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class UpdateClientAppRequest : BaseExternalApiRequest<UpdateClientAppApiResponse>, IRequest<UpdateClientAppApiResponse>
{
    [UrlParam]
    public int Id { get; set; }

    [BodyParam]
    public string Secret { get; set; } = null!;

    public int ClientAppId
    {
        get => Id;
        set => Id = value;
    }
}

public class UpdateClientAppApiResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Caption { get; set; } = null!;
    public short IsActive { get; set; }
    public bool IsClientappExclusive { get; set; }
}
