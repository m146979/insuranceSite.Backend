namespace InsuranceSite.BackEnd.Common.Routes
{
    public static class ApiManagerRoutes
    {
        public const string MedicalCentersRoute = "{0}/api/supervision/provider-medical-centers/{{corpid}}";
        public const string MedicalCenterUsersRoute = "{0}/api/supervision/mc-users/{{mcid}}/{{corpid}}";
        public const string SessionsODataRoute = "/api/EITAuthentication/Sessions";
        public const string TerminateSessionRoute = "/api/EITAuthentication/Sessions/Terminate/{sessionid}";
        #region Base Configuration
        public const string finalVersion = "/final";
        public const string BaseUrl = "/Api/BimeApi" + finalVersion;
        public const string FullDomainUrl = "{0}" + BaseUrl;
        #endregion

        #region Authentication
        public const string GetAppTokenRoute = "/api/EITAuthentication/GetAppToken";
        public const string LoginRoute = "/api/EITAuthentication/Login";
        public const string CoveredUserMobileNoRoute = "{0}/api/EITAuthentication/CoveredUserMobileNo";
        public const string ChangePasswordRoute = "{0}/api/EITAuthentication/ChangePassword";
        public const string TokenVerificationRoute = "{0}/api/EITAuthentication/verifyeittoken";
        public const string VerifyUserOtpRoute = "{0}/api/supervision/verify-user-otp-code";
        public const string SendOtpToUserRoute = "{0}/api/supervision/send-otp-to-user";
        public const string SendPasswordRecoveryToUser = "{0}/api/eitauthentication/sendpasswordrecoverytouser";
        #endregion

        #region Verification Token
        public const string VerificationTokenRoute = "{0}/common/verification-token";
        public const string VerificationTokenConfirmationRoute = "{0}/common/verification-token/confirmation";
        #endregion

        #region User Management
        public const string GetUserInfoRoute = "{0}/api/Global/GetUserInfo";
        public const string GetUserCorpRoute = "{0}/api/Global/GetCorp";
        public const string CorpUserRoute = "{0}/api/supervision/base-info/corp-users/{{userId}}";
        public const string CorpUsersRoute = "{0}/api/supervision/base-info/corp-users";
        public const string CreateUserRoute = "{0}/api/Supervision/create-user";
        public const string UserKindsRoute = "{0}/api/supervision/user-kinds";
        public const string UserMapRoute = "{0}/api/global/usermap";
        public const string UserMapUpdateRoute = "{0}/api/global/usermap/{{userMapId}}";
        public const string EditUserRoute = "{0}/api/supervision/edit-user";
        #endregion

        #region Product
        public const string ActiveProductsRoute = "{0}/api/Product/corp-used-products";
        public const string AppActiveProductsRoute = "{0}/api/Product/corp-used-products/{{appId}}";
        public const string ProductsBaseInfoRoute = "{0}/api/Product/base-info/Products";
        public const string ProductStatusRoute = "{0}/api/Product/Code-List/Product-Status";
        public const string GetListOfActiveProductsByCorpIdRoute = "{0}/api/global/activeproducts";
        #endregion

        #region Corporation 
        public const string InsuranceCorpsRoute = "{0}/api/Global/Base-info/Corporations";
        public const string GlobalInsuranceCorpsRoute = "{0}/Api/Global/InsuranceCorps";
        #endregion

        #region Application
        public const string AppBaseInfoRoute = "{0}/api/eitApplication/Base-Info/Apps";
        public const string GetProviderAppsRoute = "{0}/api/Supervision/provider-apps";
        public const string GetClientAppRoute = "{0}/api/supervision/client-apps/{1}";
        public const string EditClientAppRoute = "{0}/api/supervision/client-apps/{1}";
        #endregion

        #region Global
        public const string AnsCodelistRoute = "{0}/api/Global/Code-List/Ans";
        #endregion

        #region BimeApi
        #region Health
        public const string HealthIllnessTypesRoute = $"{FullDomainUrl}/health/code-list/illness-type";
        public const string HealthStatusRoute = $"{FullDomainUrl}/health/code-list/health-status";
        public const string HealthMCPreAuthCountRoute = $"{FullDomainUrl}/health/pre-auths/count-inquiry";
        public const string HealthDmgCasesCountandAmountRoute = $"{FullDomainUrl}/health/reports/dmg-cases-count-and-amount";
        public const string HealthDraftsCountandAmountRoute = $"{FullDomainUrl}/health/reports/drafts-count-and-amount";
        #endregion Health
        #region PremiumInstallments
        public const string PremiumInstallmentListRoute = $"{FullDomainUrl}/fiscal/premium-installments";
        public const string DebtorNoticeInstallmentsReportRoute = $"{FullDomainUrl}/fiscal/policies/report/debtor-notice-installments";
        #endregion PremiumInstallments
        #region Life
        public const string LifePolicyInfoInquiryInsuredPeople = $"{FullDomainUrl}/life/life-policies/{{{{PolicyId}}}}/info-inquiry";
        public const string GetCommitmentsReport = $"{FullDomainUrl}/life/universal-life-policies/{{{{PolicyId}}}}/report/commitments";
        #endregion
        #region LoanInfo
        public const string GetLoanInfo = $"{FullDomainUrl}/fiscal/policies/loan-info";
        #endregion
        #endregion BimeAPi

        #region Customer
        public const string CustomerPoliciesInquiryRoute = FullDomainUrl + "/common/customers/{{customerid}}/policies-inquiry";
        public const string PartyInquiryByUniqueIdentifierRoute = $"{FullDomainUrl}/common/parties/inquiry-by-unique-identifier";
        #endregion Customer

        #region supervision
        public const string CreateClientAppRoute = "{0}/api/supervision/client-apps";
        public const string AddCorpToClientAppRoute = "{0}/api/supervision/client-apps/permitted-corps";
        public const string CreateDeveloperCorpRoute = "{0}/api/global/developercorps";
        public const string GetDeveloperCorpsRoute = "{0}/api/global/developerCorps";
        public const string GetDeveloperCorpByIdRoute = "{0}/api/global/developerCorps/{1}";
        public const string LoginUserPermissionRolesRoute = "{0}/api/supervision/login-user-permission-roles";
        #endregion
    }
}
