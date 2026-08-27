namespace InsuranceSite.BackEnd.Common.Constants
{
    /// <summary>
    /// Defines role-based access permissions for the ClientApp Activation Request page.
    /// Based on task WEB-24619 (Activation Request Page) and WEB-24622 (ClientApp Management Page).
    ///
    /// Role Summary:
    /// ┌─────────────────────┬──────────────────────────────────────────────────────────────────────┐
    /// │ Role                │ Access Level                                                         │
    /// ├─────────────────────┼──────────────────────────────────────────────────────────────────────┤
    /// │ GeneralAdmin        │ Full access (read + write) to all services and pages below           │
    /// │ GeneralSupport      │ View-only (read) access to all services and pages below              │
    /// │ EITSupportUser      │ Restricted: Apimanager registration actions only (EIT company only)  │
    /// └─────────────────────┴──────────────────────────────────────────────────────────────────────┘
    /// </summary>
    public static class ClientAppActivationPermissions
    {
        /// <summary>
        /// Roles that have full access to the ClientApp Activation services and page.
        /// Grants: read + write on all services listed below.
        /// </summary>
        public static readonly string[] FullAccessRoles =
        {
            RoleConstants.GeneralAdmin
        };

        /// <summary>
        /// Roles that have view-only access to the ClientApp Activation services and page.
        /// Grants: read-only on all services listed below.
        /// </summary>
        public static readonly string[] ViewOnlyRoles =
        {
            RoleConstants.GeneralSupport
        };

        /// <summary>
        /// Roles that can perform Apimanager registration actions.
        /// These actions are ONLY available to users whose company is EIT (Fanavarane).
        /// Grants:
        ///   - Register app in Apimanager (ثبت برنامه در Apimanager)
        ///   - Add insurance company to app in Apimanager (اضافه کردن شرکت بیمه به برنامه در Apimanager)
        ///   - Register new developer company in Apimanager (ثبت شرکت توسعه دهنده در Apimanager)
        /// </summary>
        public static readonly string[] ApimanagerActionRoles =
        {
            RoleConstants.EITSupportUser
        };

        /// <summary>
        /// All roles that are allowed any level of access to the ClientApp Activation page.
        /// </summary>
        public static readonly string[] AllAllowedRoles =
        {
            RoleConstants.GeneralAdmin,
            RoleConstants.GeneralSupport,
            RoleConstants.EITSupportUser
        };

        /// <summary>
        /// Services and pages accessible by GeneralAdmin (full) and GeneralSupport (view-only).
        ///
        /// Services:
        ///   - api/Global/InsuranceCorps                         (Insurance company list)
        ///   - api/supervision/provider-apps                     (Insurance company app list)
        ///   - api/global/developerCorps                         (Developer company list and registration)
        ///   - api/supervision/client-apps/permitted-corps       (Add insurance company to app)
        ///   - api/supervision/client-apps                       (App registration - Supervision/Client-Apps)
        ///
        /// Pages:
        ///   - ClientApp Activation Request page (صفحه درخواست فعالسازی برنامه‌ها)
        /// </summary>
        public static class ServiceRoutes
        {
            public const string InsuranceCorps = "api/Global/InsuranceCorps";
            public const string ProviderApps = "api/supervision/provider-apps";
            public const string DeveloperCorps = "api/global/developerCorps";
            public const string AddCorpToClientApp = "api/supervision/client-apps/permitted-corps";
            public const string ClientApps = "api/supervision/client-apps";
        }

        /// <summary>
        /// Business rule constants for UI visibility and access control.
        /// </summary>
        public static class BusinessRules
        {
            /// <summary>
            /// "Add New App" button must NOT be shown to users belonging to the EIT (Fanavarane) company.
            /// قانون: گزینه «اضافه کردن برنامه جدید» درصورتی نمایش داده شود که شرکت کاربر لاگین، فناوران نباشد.
            /// </summary>
            public const string AddNewAppHiddenForEITCompany =
                "AddNewApp button is hidden for users whose company is EIT/Fanavarane";

            /// <summary>
            /// "Register App Password" button is only shown to insurance company users
            /// AND only when the app status is FinalActivation (فعال سازی نهایی).
            /// قانون: گزینه «ثبت رمز عبور برنامه» تنها برای کاربران شرکت‌های بیمه و در وضعیت «فعال سازی نهایی» نمایش داده شود.
            /// </summary>
            public const string RegisterPasswordOnlyForInsuranceOnFinalActivation =
                "RegisterPassword button is only visible to insurance company users when app status is FinalActivation";

            /// <summary>
            /// Apimanager action buttons (register app, add insurance corp, register developer corp)
            /// are ONLY shown to EIT company users with the EITSupportUser role.
            /// قانون: گزینه‌های Apimanager تنها برای کاربران شرکت فناوران با نقش EITSupportUser نمایش داده شود.
            /// </summary>
            public const string ApimanagerActionsOnlyForEITSupportUser =
                "Apimanager action buttons are only visible to EIT company users with EITSupportUser role";

            /// <summary>
            /// App status values used in ClientAppStatus field.
            /// </summary>
            public static class AppStatus
            {
                public const string InitialRegistration = "ثبت اولیه";
                public const string RegisteredInApimanager = "ثبت در Apimanager";
                public const string FinalActivation = "فعال سازی نهایی";
            }

            /// <summary>
            /// Developer company status values used in DeveloperCorpStatus field.
            /// </summary>
            public static class DeveloperCorpStatus
            {
                public const string InitialRegistration = "ثبت اولیه";
                public const string FinalActivation = "فعال سازی نهایی";
            }
        }
    }
}
