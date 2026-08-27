namespace InsuranceSite.BackEnd.Common.Constants
{
    /// <summary>
    /// Defines role name constants used for authorization across the application.
    /// Source: WEB-24619, WEB-24622 – ClientApp Activation Page role access requirements.
    /// </summary>
    public static class RoleConstants
    {
        /// <summary>
        /// General administrator role. Has full access to all ClientApp activation services and pages.
        /// </summary>
        public const string GeneralAdmin = "GeneralAdmin";

        /// <summary>
        /// General support role. Has view-only (read) access to all ClientApp activation services and pages.
        /// </summary>
        public const string GeneralSupport = "GeneralSupport";

        /// <summary>
        /// EIT (Fanavarane) support user role.
        /// Only visible to users belonging to the EIT company.
        /// Has restricted functional access: can register apps in Apimanager,
        /// add insurance companies to apps, and register new developer companies in Apimanager.
        /// </summary>
        public const string EITSupportUser = "EITSupportUser";
    }
}
