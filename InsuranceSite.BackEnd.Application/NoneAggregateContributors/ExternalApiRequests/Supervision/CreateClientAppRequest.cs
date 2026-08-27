using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;

public class CreateClientAppRequest : BaseExternalApiRequest<CreateClientAppApiResponse>, IRequest<CreateClientAppApiResponse>
{
    [BodyParam]
    public string Caption { get; set; } = null!;

    [BodyParam]
    public string Name { get; set; } = null!;

    public string NameFa
    {
        get => Caption;
        set => Caption = value;
    }

    public string NameEn
    {
        get => Name;
        set => Name = value;
    }

    [BodyParam]
    public int DeveloperCorpId { get; set; }

    public int DeveloperCorp
    {
        get => DeveloperCorpId;
        set => DeveloperCorpId = value;
    }
}

public class CreateClientAppApiResponse
{
    public int? Id { get; set; }
    public string Name { get; set; } = null!;
    public string Caption { get; set; } = null!;
    public short IsActive { get; set; }
    public bool IsClientappExclusive { get; set; }
}
