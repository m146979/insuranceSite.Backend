

namespace InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS
{
    public interface ICommandHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : ICommand<TResponse>
    {
    }
    public interface ICommandHandler<in TRequest> : IRequestHandler<TRequest>
    where TRequest : ICommand
    {
    }
}
