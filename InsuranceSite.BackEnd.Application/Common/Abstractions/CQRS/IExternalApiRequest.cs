

namespace InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS
{
    public interface IExternalApiRequest<out TResponse> : IRequest<TResponse>;
    public interface IExternalApiRequest : IRequest;

    public interface IExternalApiRequestHandler<in TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
        where TRequest : IExternalApiRequest<TResponse>;

    public interface IExternalApiRequestHandler<in TRequest> : IRequestHandler<TRequest>
    where TRequest : IExternalApiRequest;

}
