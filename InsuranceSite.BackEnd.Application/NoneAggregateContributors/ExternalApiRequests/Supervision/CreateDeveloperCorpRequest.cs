using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class CreateDeveloperCorpRequest : BaseExternalApiRequest<CreateDeveloperCorpApiResponse>, IRequest<CreateDeveloperCorpApiResponse>
{
    [BodyParam]
    public string Title { get; set; } = null!;

    [BodyParam]
    public string Name { get; set; } = null!;

    [BodyParam]
    public string NationalCode { get; set; } = null!;

    [BodyParam]
    public short? IsActive { get; set; }

    [BodyParam]
    public string WebSiteAddresses { get; set; } = null!;
}

public class CreateDeveloperCorpApiResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string NationalCode { get; set; } = null!;
    public short? IsActive { get; set; }
    public string WebSiteAddresses { get; set; } = null!;
    public short Type { get; set; }
}
