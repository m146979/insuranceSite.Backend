
namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Log
{
    internal class ErrorLogDto
    {
        public string ErrorMessage { get; set; } = null!;
        public string CallStack { get; set; } = null!;
        public int RequestLogId { get; set; }
        public LogDto RequestLog { get; set; } = null!;
    }
}

