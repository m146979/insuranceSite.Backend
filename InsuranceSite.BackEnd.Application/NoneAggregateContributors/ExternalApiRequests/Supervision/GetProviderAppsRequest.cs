using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class GetProviderAppsRequest : BaseExternalApiRequest<List<ProviderAppResponse>>, IRequest<List<ProviderAppResponse>>
{
}

public class ProviderAppResponse
{
    public byte Id { get; set; }
    public string ProviderCorp { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Caption { get; set; } = null!;
    public short IsActive { get; set; }
    public short ClientAppTypeID { get; set; }
    public short? IsCIICodingEnabled { get; set; }
    public int DeveloperCorp { get; set; }
    public bool IsPrivate { get; set; }
    public bool IsClientappExclusive { get; set; }
}
