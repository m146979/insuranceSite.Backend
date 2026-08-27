using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;


using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS
{
    public interface IQueryHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : IQuery<TResponse>
    {
    }

}
