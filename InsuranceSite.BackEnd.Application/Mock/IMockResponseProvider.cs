namespace InsuranceSite.BackEnd.Application.Mock;

public interface IMockResponseProvider
{
    bool TryGetResponse<TResponse>(object request, out TResponse response);
}