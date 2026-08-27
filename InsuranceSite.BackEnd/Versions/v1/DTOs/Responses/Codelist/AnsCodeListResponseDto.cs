using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist
{
    internal class AnsCodelistResponseDto
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
    }
}

