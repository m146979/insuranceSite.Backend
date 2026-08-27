using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Login;


namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Commands.Login
{
    public interface ILoginCommand : IRequest<ILoginResponse>
    {
        string Username { get; set; }
        string Password { get; set; }
        string AppToken { get; set; }
    }



}
