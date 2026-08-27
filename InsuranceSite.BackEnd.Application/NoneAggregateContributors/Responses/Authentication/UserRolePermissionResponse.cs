using System.Collections.ObjectModel;
namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication;

public class FeaturePermissionResponseDto
{
    public int FeatureId { get; set; }
    public int PermissionKind { get; set; }
}

public class UserRolePermissionResponse
{
    public int RoleId { get; set; }
    public string Name { get; set; } = null!;
    public Collection<FeaturePermissionResponseDto> FeaturePermissions { get; } = new();
}