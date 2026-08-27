using MediatR;
using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base
{
    public class BaseExternalApiRequest<TResponse> : BaseExternalApiRequest, IExternalApiRequest<TResponse>
    {
    }

    public class BaseExternalApiRequest : IExternalApiRequest
    {
        [HeaderParam]
        public int? CorpId { get; set; }

        [HeaderParam]
        public int ContractId { get; set; }
    }
}
