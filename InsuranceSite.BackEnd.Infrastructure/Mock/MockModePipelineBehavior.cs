using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InsuranceSite.BackEnd.Infrastructure.Mock;

public class MockModePipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly MockModeOptions _options;
    private readonly IMockResponseProvider _mockResponseProvider;
    private readonly ILogger<MockModePipelineBehavior<TRequest, TResponse>> _logger;

    public MockModePipelineBehavior(
        IOptions<MockModeOptions> options,
        IMockResponseProvider mockResponseProvider,
        ILogger<MockModePipelineBehavior<TRequest, TResponse>> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
        _mockResponseProvider = mockResponseProvider;
        _logger = logger;
    }

    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(request, next);
    }

    private async Task<TResponse> HandleCoreAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next)
    {
        if (!ShouldMock(typeof(TRequest)))
            return await next().ConfigureAwait(false);

        if (_mockResponseProvider.TryGetResponse(request, out TResponse response))
        {
            _logger.LogDebug("MockMode: returning mock response for {RequestType}", typeof(TRequest).Name);
            return response;
        }

        _logger.LogWarning("MockMode: no mock registered for {RequestType}, falling through to real handler", typeof(TRequest).Name);
        return await next().ConfigureAwait(false);
    }

    private bool ShouldMock(Type requestType)
    {
        if (_options.MockApiManagerOnly && !_options.Enabled)
            return IsExternalApiRequest(requestType);

        if (!_options.Enabled)
            return false;

        if (requestType == typeof(TokenRequest))
            return true;

        if (IsExternalApiRequest(requestType))
            return true;

        if (typeof(ICommand).IsAssignableFrom(requestType))
            return true;

        if (ImplementsOpenGeneric(requestType, typeof(ICommand<>)))
            return true;

        if (ImplementsOpenGeneric(requestType, typeof(IQuery<>)))
            return true;

        return false;
    }

    private static bool IsExternalApiRequest(Type requestType)
    {
        if (typeof(IExternalApiRequest).IsAssignableFrom(requestType))
            return true;

        if (ImplementsOpenGeneric(requestType, typeof(IExternalApiRequest<>)))
            return true;

        return false;
    }

    private static bool ImplementsOpenGeneric(Type type, Type openGeneric)
    {
        return type.GetInterfaces()
            .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openGeneric);
    }
}