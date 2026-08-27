using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Login;


using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Commands.Login
{
    public interface IAppLoginCommand : IRequest<IAppLoginResponse>
    {
        string AppName { get; set; }
        string Secret { get; set; }
    }



}
