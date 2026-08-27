namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.ClientApp;

internal class RegisterClientAppRequestDto
{
    public string NameFa { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public string DeveloperCorpNameFa { get; set; } = null!;
    public string DeveloperCorpNameEn { get; set; } = null!;
}
