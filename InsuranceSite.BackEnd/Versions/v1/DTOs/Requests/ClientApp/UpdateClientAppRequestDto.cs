namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.ClientApp;

internal class UpdateClientAppRequestDto
{
    public int ClientAppId { get; set; }
    public string ClientAppNameFa { get; set; } = null!;
    public string ClientAppNameEn { get; set; } = null!;
    public string DeveloperCorpNameFa { get; set; } = null!;
    public string DeveloperCorpNameEn { get; set; } = null!;
}

