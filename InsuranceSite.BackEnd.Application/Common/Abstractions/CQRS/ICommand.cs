

using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS
{
    public interface ICommand : IRequest
    {

    }
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
}
