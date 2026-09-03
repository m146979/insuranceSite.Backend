using InsuranceSite.BackEnd.Infrastructure.Mock;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Mock
{
    public class MockUserProfilesTests
    {
        [Theory]
        [InlineData(null, 1)]
        [InlineData("", 1)]
        [InlineData("   ", 1)]
        [InlineData("dingbinesh_apimanager46", 0)]
        [InlineData("FANAVARAN", 0)]
        [InlineData("dingbinesh_apimanager21", 101)]
        [InlineData("mockuser", 1)]
        [InlineData("generalsupport", 1)]
        [InlineData("unknown-user", 1)]
        public void ResolveCorpId_ReturnsExpectedCorp(string? username, int expected)
        {
            Assert.Equal(expected, MockUserProfiles.ResolveCorpId(username));
        }

        [Theory]
        [InlineData("dingbinesh_apimanager46", true)]
        [InlineData("fanavaran", true)]
        [InlineData("mockuser", false)]
        [InlineData(null, false)]
        public void IsFanavaran_DetectsFanavaranUsers(string? username, bool expected)
        {
            Assert.Equal(expected, MockUserProfiles.IsFanavaran(username));
        }

        [Fact]
        public void ResolveRoles_BlankUsername_DefaultsToAdmin()
        {
            Assert.Equal(["Admin"], MockUserProfiles.ResolveRoles("  "));
        }

        [Fact]
        public void ResolveRoles_FanavaranManager_HasEitSupportRole()
        {
            var roles = MockUserProfiles.ResolveRoles("dingbinesh_apimanager46");

            Assert.Contains("Admin", roles);
            Assert.Contains("EITSupportUser", roles);
        }

        [Fact]
        public void ResolveRoles_GeneralSupport_HasThreeRoles()
        {
            var roles = MockUserProfiles.ResolveRoles("generalsupport");

            Assert.Equal(3, roles.Length);
            Assert.Contains("GeneralSupport", roles);
        }

        [Fact]
        public void ResolveRoles_UnknownUser_DefaultsToAdmin()
        {
            Assert.Equal(["Admin"], MockUserProfiles.ResolveRoles("someone-else"));
        }
    }
}
