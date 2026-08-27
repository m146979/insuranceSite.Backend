
namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Log
{
    internal class LogDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string BrowserName { get; set; } = null!;
        public string BrowserVersion { get; set; } = null!;
        public string Os { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string HttpMethod { get; set; } = null!;
        public string IpAddress { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Headers { get; set; } = null!;
        public bool IsSuccessful { get; set; }
    }
}

