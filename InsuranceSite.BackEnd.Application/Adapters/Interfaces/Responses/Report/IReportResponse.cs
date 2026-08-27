using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.BaseResponse;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Report
{
    public interface IReportResponse : IBaseResponse
    {
        public Collection<IProductStats> ProductStats { get; }
    }
}