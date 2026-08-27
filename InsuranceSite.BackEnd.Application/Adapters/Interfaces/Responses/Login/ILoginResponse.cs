using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.BaseResponse;

namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Login
{
    public interface ILoginResponse : IBaseResponse
    {
        string AuthenticationToken { get; set; }
    }

}
