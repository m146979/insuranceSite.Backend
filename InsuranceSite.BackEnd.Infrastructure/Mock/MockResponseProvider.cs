

namespace InsuranceSite.BackEnd.Infrastructure.Mock;

public class MockResponseProvider : IMockResponseProvider
{
    private readonly Dictionary<Type, Func<object, object>> _handlers;

    public MockResponseProvider(ILoginFlowMockService loginFlowMockService)
    {
        _handlers = [];
        LoginMockResponses.Register(_handlers, loginFlowMockService);
    }

    public bool TryGetResponse<TResponse>(object request, out TResponse response)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (_handlers.TryGetValue(request.GetType(), out var factory))
        {
            response = (TResponse)factory(request);
            return true;
        }

        response = default!;
        return false;
    }
}