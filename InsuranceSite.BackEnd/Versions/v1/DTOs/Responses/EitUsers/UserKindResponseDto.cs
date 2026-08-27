using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers
{
    internal class UserKindResponseDto : BaseResponseDto
    {
        public int ChangedBy { get; set; }
        public DateTime ChangedOn { get; set; }
        public int Id { get; set; }
        public string InternalName { get; set; } = string.Empty;
        public int IsFixedRole { get; set; }
        public int IsRootRole { get; set; }
        public string Name { get; set; } = string.Empty;
        public short Project { get; set; }
        public Collection<RoleFeaturePermissionDto> RoleFeaturePermissionList { get; } = new();
    }

    internal class RoleFeaturePermissionDto
    {
        public int AllEntityKindsAreAllowed { get; set; }
        public int ChangedBy { get; set; }
        public DateTime ChangedOn { get; set; }
        public int Feature { get; set; }
        public int Id { get; set; }
        public int PermissionKind { get; set; }
        public int Role { get; set; }
    }
}

