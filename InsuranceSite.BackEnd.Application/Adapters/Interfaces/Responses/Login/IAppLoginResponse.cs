using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.BaseResponse;

namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Login
{
    public interface IAppLoginResponse : IBaseResponse
    {
        string AppToken { get; set; }
    }

}
