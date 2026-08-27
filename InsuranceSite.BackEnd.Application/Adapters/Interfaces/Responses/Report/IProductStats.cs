namespace InsuranceSite.BackEnd.Application.Adapters.Interfaces.Responses.Report
{
    public interface IProductStats
    {
        int? Faild { get; set; }
        int Feature { get; set; }
        int? Running { get; set; }
        int Succeed { get; set; }
        string Title { get; set; }
        int Total { get; set; }
        string URL { get; set; }
    }
}