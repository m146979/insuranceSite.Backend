namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.ClientApp;

internal class AddCorpToClientAppRequestDto
{
    public int CorpId { get; set; }
    public int? SelectedClientAppId { get; set; }
}

