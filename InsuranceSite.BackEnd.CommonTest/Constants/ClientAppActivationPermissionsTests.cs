using InsuranceSite.BackEnd.Common.Constants;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Constants
{
    public class ClientAppActivationPermissionsTests
    {
        [Fact]
        public void FullAccessRoles_ContainsGeneralAdmin()
        {
            Assert.Contains(RoleConstants.GeneralAdmin, ClientAppActivationPermissions.FullAccessRoles);
        }

        [Fact]
        public void ViewOnlyRoles_ContainsGeneralSupport()
        {
            Assert.Contains(RoleConstants.GeneralSupport, ClientAppActivationPermissions.ViewOnlyRoles);
        }

        [Fact]
        public void ApimanagerActionRoles_ContainsEitSupportUser()
        {
            Assert.Contains(RoleConstants.EITSupportUser, ClientAppActivationPermissions.ApimanagerActionRoles);
        }

        [Fact]
        public void AllAllowedRoles_ContainsAllThreeRoles()
        {
            Assert.Equal(3, ClientAppActivationPermissions.AllAllowedRoles.Length);
            Assert.Contains(RoleConstants.GeneralAdmin, ClientAppActivationPermissions.AllAllowedRoles);
            Assert.Contains(RoleConstants.GeneralSupport, ClientAppActivationPermissions.AllAllowedRoles);
            Assert.Contains(RoleConstants.EITSupportUser, ClientAppActivationPermissions.AllAllowedRoles);
        }

        [Fact]
        public void ServiceRoutes_HaveExpectedValues()
        {
            Assert.Equal("api/Global/InsuranceCorps", ClientAppActivationPermissions.ServiceRoutes.InsuranceCorps);
            Assert.Equal("api/supervision/provider-apps", ClientAppActivationPermissions.ServiceRoutes.ProviderApps);
            Assert.Equal("api/global/developerCorps", ClientAppActivationPermissions.ServiceRoutes.DeveloperCorps);
            Assert.Equal("api/supervision/client-apps/permitted-corps", ClientAppActivationPermissions.ServiceRoutes.AddCorpToClientApp);
            Assert.Equal("api/supervision/client-apps", ClientAppActivationPermissions.ServiceRoutes.ClientApps);
        }

        [Fact]
        public void BusinessRules_DescriptionsArePresent()
        {
            Assert.False(string.IsNullOrWhiteSpace(
                ClientAppActivationPermissions.BusinessRules.AddNewAppHiddenForEITCompany));
            Assert.False(string.IsNullOrWhiteSpace(
                ClientAppActivationPermissions.BusinessRules.RegisterPasswordOnlyForInsuranceOnFinalActivation));
            Assert.False(string.IsNullOrWhiteSpace(
                ClientAppActivationPermissions.BusinessRules.ApimanagerActionsOnlyForEITSupportUser));
        }

        [Fact]
        public void AppStatus_ValuesArePresent()
        {
            Assert.False(string.IsNullOrWhiteSpace(ClientAppActivationPermissions.BusinessRules.AppStatus.InitialRegistration));
            Assert.False(string.IsNullOrWhiteSpace(ClientAppActivationPermissions.BusinessRules.AppStatus.RegisteredInApimanager));
            Assert.False(string.IsNullOrWhiteSpace(ClientAppActivationPermissions.BusinessRules.AppStatus.FinalActivation));
        }

        [Fact]
        public void DeveloperCorpStatus_ValuesArePresent()
        {
            Assert.False(string.IsNullOrWhiteSpace(ClientAppActivationPermissions.BusinessRules.DeveloperCorpStatus.InitialRegistration));
            Assert.False(string.IsNullOrWhiteSpace(ClientAppActivationPermissions.BusinessRules.DeveloperCorpStatus.FinalActivation));
        }
    }
}
