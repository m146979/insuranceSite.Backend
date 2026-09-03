using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;
using System.Collections.ObjectModel;


namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers
{
    public class UserKindResponse : BaseResponse
    {
        public int ChangedBy { get; set; }
        public DateTime ChangedOn { get; set; }
        public int Id { get; set; }
        public string InternalName { get; set; } = string.Empty;
        public int IsFixedRole { get; set; }
        public int IsRootRole { get; set; }
        public string Name { get; set; } = string.Empty;
        public short? Project { get; set; }
        public Collection<RoleFeaturePermission> RoleFeaturePermissionList { get; } = [];
    }

    public class RoleFeaturePermission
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