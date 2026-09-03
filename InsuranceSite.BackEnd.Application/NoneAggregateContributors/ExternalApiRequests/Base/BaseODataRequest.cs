using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;

using InsuranceSite.BackEnd.Infrastructure.Annotations;


namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base
{
    /// <summary>
    /// A base class for OData requests that includes common query parameters.
    /// </summary>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    public abstract class BaseODataRequest<TResponse> : BaseExternalApiRequest<TResponse>
    {
        [ODataFilter]
        public string Filter { get; set; } = null!;

        [ODataTop]
        public int? Top { get; set; } = 20;

        [ODataSkip]
        public int? Skip { get; set; } = 0;

        [ODataOrderBy]
        public string OrderBy { get; set; } = null!;
    }

    public abstract class BaseODataQuery<TResponse> : IQuery<TResponse>
    {
        [ODataFilter]
        public string Filter { get; set; } = null!;

        [ODataTop]
        public int? Top { get; set; } = 20;

        [ODataSkip]
        public int? Skip { get; set; } = 0;

        [ODataOrderBy]
        public string OrderBy { get; set; } = null!;
    }
}