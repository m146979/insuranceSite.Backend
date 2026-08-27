namespace InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces
{
    public interface IAppTokenProvider
    {
        string? GetToken();
    }
}
