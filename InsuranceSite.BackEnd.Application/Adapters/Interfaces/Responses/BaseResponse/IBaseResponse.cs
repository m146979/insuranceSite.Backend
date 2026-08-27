namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.BaseResponse
{
    public interface IBaseResponse
    {
        bool Success { get; set; }
        string ErrorMessage { get; set; }
    }
}
