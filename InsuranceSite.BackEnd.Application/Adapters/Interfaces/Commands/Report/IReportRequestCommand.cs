using InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Report;


namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Commands.Report
{
    public interface IReportRequestCommand : IRequest<IReportResponse>
    {

        string ApiURL { get; set; }
        int? Product { get; set; }
        int Provider { get; set; }
        int Consumer { get; set; }
        string FromDate { get; set; }
        string ToDate { get; set; }

    }
}