
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Corp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Common.Constants;
using System.Text.RegularExpressions;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;

namespace InsuranceSite.BackEnd.Infrastructure.Mock;

internal static class LoginMockResponses
{
    public const string MockAuthToken = "mock-authentication-token-00000000-0000-0000-0000-000000000001";
    public const string MockAppToken = "mock-app-token-00000000-0000-0000-0000-000000000002";
    private const int MockSessionId = 1001;

    public static void Register(Dictionary<Type, Func<object, object>> registry, ILoginFlowMockService loginFlowMockService)
    {
        registry[typeof(LoginRequest)] = request =>
        {
            var loginRequest = (LoginRequest)request;
            var username = ResolveUsername(loginRequest.Username);

            return new LoginResponse
            {
                // Mock login response. NeedChangePassword is a DTO flag ("0"/"1"), not a credential value.
                // In MockMode no real password is transmitted; this is test scaffolding excluded from production images.
                AuthenticationToken = MockAuthToken,
                NeedChangePassword = "0",
                FarsiName = "کاربر آزمایشی",
                UserId = "1",
                UserName = username
            };
        };

        registry[typeof(AppLoginRequest)] = _ => new AppLoginResponse { AppToken = MockAppToken };

        registry[typeof(ServiceJobLoginRequest)] = _ => new ServiceJobLoginResponse { AuthenticationToken = MockAuthToken };

        registry[typeof(GetUserCorpRequest)] = _ => new UserCorpResponse
        {
            Id = 1,
            IsActive = 1,
            IsAPIConsumer = true,
            IsAPIProvider = true,
            Logo = string.Empty
        };

        registry[typeof(LifePolicyInfoInquiryInsuredRequest)] = _ =>
        {
            var resp = new LifePolicyInfoInquiryInsuredResponse
            {
                CapitalChangePercent = 100,
                MainCapital = 120,
                PolicyId = 3032346,
                PrmChangePercent = 490,
                PolicyStatus = 4,
            };
            resp.InsuredPeople.Add(new LifePolicyInfoInquiryInsuredPersonResponse
            {
                FullName = "سهیل پارسی",
                Gender = "مرد",
                InsuredPersonId = 1213443,
                Nationality = "ایرانی"
            });
            resp.InsuredPeople.Add(new LifePolicyInfoInquiryInsuredPersonResponse
            {
                FullName = "مهدی جلیل زاده",
                Gender = "مرد",
                InsuredPersonId = 1213455,
                Nationality = "ایرانی"
            });
            return resp;
        };

        registry[typeof(GetLoanInfoRequest)] = _ =>
        {
            var resp = new GetLoanInfoResponse
            {
                PayerCustomerFullName = "3408601 3408601 کد 3408601",
            };
            resp.LoanDebtorNotices.Add(new FiscalPolicyLoanInfoLoanDebtorNoticResponse
            {
                Id = 147842002,
                InstallmentYear = 1,
                LoanId = 32756,
                LoanInstallmentsPrintEnabled = false,
                NotPaidInstallmentCount = 0,
                RegistrationDate = "1396/04/04"
            });
            resp.Loans.Add(new FiscalPolicyLoanInfoLoanResponse
            {
                Id = 32756,
                LoanContractPrintEnabled = false,
                LoanNo = 4
            });
            return resp;
        };

        byte[] reportBytes =
        [
            0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34, 0x0A,
            0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A,

            0x31, 0x20, 0x30, 0x20, 0x6F, 0x62, 0x6A, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x54, 0x79, 0x70, 0x65, 0x20,
            0x2F, 0x43, 0x61, 0x74, 0x61, 0x6C, 0x6F, 0x67, 0x20,
            0x2F, 0x50, 0x61, 0x67, 0x65, 0x73, 0x20, 0x32, 0x20,
            0x30, 0x20, 0x52, 0x20, 0x3E, 0x3E, 0x0A,
            0x65, 0x6E, 0x64, 0x6F, 0x62, 0x6A, 0x0A,

            0x32, 0x20, 0x30, 0x20, 0x6F, 0x62, 0x6A, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x54, 0x79, 0x70, 0x65, 0x20,
            0x2F, 0x50, 0x61, 0x67, 0x65, 0x73, 0x20, 0x2F, 0x4B,
            0x69, 0x64, 0x73, 0x20, 0x5B, 0x33, 0x20, 0x30, 0x20,
            0x52, 0x5D, 0x20, 0x2F, 0x43, 0x6F, 0x75, 0x6E, 0x74,
            0x20, 0x31, 0x20, 0x3E, 0x3E, 0x0A,
            0x65, 0x6E, 0x64, 0x6F, 0x62, 0x6A, 0x0A,

            0x33, 0x20, 0x30, 0x20, 0x6F, 0x62, 0x6A, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x54, 0x79, 0x70, 0x65, 0x20,
            0x2F, 0x50, 0x61, 0x67, 0x65, 0x20, 0x2F, 0x50, 0x61,
            0x72, 0x65, 0x6E, 0x74, 0x20, 0x32, 0x20, 0x30, 0x20,
            0x52, 0x20, 0x2F, 0x4D, 0x65, 0x64, 0x69, 0x61, 0x42,
            0x6F, 0x78, 0x20, 0x5B, 0x30, 0x20, 0x30, 0x20, 0x35,
            0x39, 0x35, 0x20, 0x38, 0x34, 0x32, 0x5D, 0x20,
            0x2F, 0x52, 0x65, 0x73, 0x6F, 0x75, 0x72, 0x63, 0x65,
            0x73, 0x20, 0x3C, 0x3C, 0x20, 0x2F, 0x46, 0x6F, 0x6E,
            0x74, 0x20, 0x3C, 0x3C, 0x20, 0x2F, 0x46, 0x31, 0x20,
            0x34, 0x20, 0x30, 0x20, 0x52, 0x20, 0x3E, 0x3E, 0x20,
            0x3E, 0x3E, 0x20, 0x2F, 0x43, 0x6F, 0x6E, 0x74, 0x65,
            0x6E, 0x74, 0x73, 0x20, 0x35, 0x20, 0x30, 0x20, 0x52,
            0x20, 0x3E, 0x3E, 0x0A,
            0x65, 0x6E, 0x64, 0x6F, 0x62, 0x6A, 0x0A,

            0x34, 0x20, 0x30, 0x20, 0x6F, 0x62, 0x6A, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x54, 0x79, 0x70, 0x65, 0x20,
            0x2F, 0x46, 0x6F, 0x6E, 0x74, 0x20, 0x2F, 0x53, 0x75,
            0x62, 0x74, 0x79, 0x70, 0x65, 0x20, 0x2F, 0x54, 0x79,
            0x70, 0x65, 0x31, 0x20, 0x2F, 0x42, 0x61, 0x73, 0x65,
            0x46, 0x6F, 0x6E, 0x74, 0x20, 0x2F, 0x48, 0x65, 0x6C,
            0x76, 0x65, 0x74, 0x69, 0x63, 0x61, 0x20, 0x3E, 0x3E,
            0x0A, 0x65, 0x6E, 0x64, 0x6F, 0x62, 0x6A, 0x0A,

            0x35, 0x20, 0x30, 0x20, 0x6F, 0x62, 0x6A, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x4C, 0x65, 0x6E, 0x67, 0x74,
            0x68, 0x20, 0x34, 0x34, 0x20, 0x3E, 0x3E, 0x0A,
            0x73, 0x74, 0x72, 0x65, 0x61, 0x6D, 0x0A,
            0x42, 0x54, 0x20, 0x2F, 0x46, 0x31, 0x20, 0x32, 0x34,
            0x20, 0x54, 0x66, 0x20, 0x31, 0x30, 0x30, 0x20, 0x37,
            0x30, 0x30, 0x20, 0x54, 0x64, 0x20, 0x28, 0x54, 0x65,
            0x73, 0x74, 0x20, 0x50, 0x44, 0x46, 0x29, 0x20, 0x54,
            0x6A, 0x20, 0x45, 0x54, 0x0A,
            0x65, 0x6E, 0x64, 0x73, 0x74, 0x72, 0x65, 0x61, 0x6D,
            0x0A, 0x65, 0x6E, 0x64, 0x6F, 0x62, 0x6A, 0x0A,

            0x78, 0x72, 0x65, 0x66, 0x0A,
            0x30, 0x20, 0x36, 0x0A,
            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x36, 0x35, 0x35, 0x33, 0x35, 0x20, 0x66, 0x20, 0x0A,

            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x35, 0x20, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x6E, 0x20, 0x0A,
            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x37, 0x34, 0x20, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x6E, 0x20, 0x0A,
            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x34, 0x34, 0x20, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x6E, 0x20, 0x0A,
            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x32, 0x37, 0x33, 0x20, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x6E, 0x20, 0x0A,
            0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x33, 0x34, 0x39, 0x20, 0x30, 0x30, 0x30, 0x30, 0x30, 0x20, 0x6E, 0x20, 0x0A,

            0x74, 0x72, 0x61, 0x69, 0x6C, 0x65, 0x72, 0x0A,
            0x3C, 0x3C, 0x20, 0x2F, 0x53, 0x69, 0x7A, 0x65, 0x20,
            0x36, 0x20, 0x2F, 0x52, 0x6F, 0x6F, 0x74, 0x20, 0x31,
            0x20, 0x30, 0x20, 0x52, 0x20, 0x3E, 0x3E, 0x0A,
            0x73, 0x74, 0x61, 0x72, 0x74, 0x78, 0x72, 0x65, 0x66,
            0x0A, 0x34, 0x30, 0x37, 0x0A,
            0x25, 0x25, 0x45, 0x4F, 0x46, 0x0A
        ];

        registry[typeof(GetCommitmentsReportRequest)] = _ => reportBytes;

        registry[typeof(LoginUserPermissionRolesRequest)] = _ =>
        {
            var role = new UserRolePermissionResponse { RoleId = 1, Name = "MockAdmin" };
            foreach (var id in MockPermissions.All)
                role.FeaturePermissions.Add(new FeaturePermissionResponseDto { FeatureId = id, PermissionKind = 1 });
            return new List<UserRolePermissionResponse> { role };
        };

        registry[typeof(GetSessionsODataRequest)] = request =>
        {
            var sessionRequest = (GetSessionsODataRequest)request;
            var username = ExtractUsernameFromFilter(sessionRequest.Filter) ?? "mockuser";

            return new List<SessionResponse>
            {
                new()
                {
                    Id = MockSessionId,
                    ClientAppInfo = AppConstants.ApiInsightAppId,
                    IP = "127.0.0.1",
                    LoginTime = DateTime.UtcNow.AddHours(-2),
                    LogoutTime = null,
                    Status = 1,
                    UserAgent = "MockBrowser/1.0",
                    UserName = username
                }
            };
        };

        registry[typeof(TokenVerificationRequest)] = _ => MediatR.Unit.Value;

        registry[typeof(TokenRequest)] = request =>
            loginFlowMockService.CreateTokenResponse((TokenRequest)request);

        registry[typeof(TokenValidationRequest)] = request =>
            loginFlowMockService.ValidateToken((TokenValidationRequest)request);

        registry[typeof(SendOtpToUserRequest)] = _ => MediatR.Unit.Value;

        registry[typeof(VerifyUserOtpCodeRequest)] = request =>
        {
            var verifyRequest = (VerifyUserOtpCodeRequest)request;
            return new VerifyUserOtpCodeResponse { Value = verifyRequest.OtpCodeToVerify == "12345" };
        };

        registry[typeof(MyBimegozarCodesRequest)] = request =>
        {
            var myRequest = (MyBimegozarCodesRequest)request;
            var resp = new MyBimegozarCodesResponse();
            resp.BimegozarCodes.Add(new BimegozarCodeOption
            {
                
                Code = "8081654",
                BirthDate = FormatShamsi(myRequest.PartyInquiry.BirthYear, myRequest.PartyInquiry.BirthMonth, myRequest.PartyInquiry.BirthDay),
                FullName = "کاربر تستی"
                
            });
            resp.BimegozarCodes.Add(new BimegozarCodeOption
            {
                
                Code = "8134456",
                BirthDate = FormatShamsi(myRequest.PartyInquiry.BirthYear, myRequest.PartyInquiry.BirthMonth, myRequest.PartyInquiry.BirthDay),
                FullName = "کاربر تستی"
                
            });
            return resp;
        };

        registry[typeof(PartyInquiryByUniqueIdentifierRequest)] = request =>
        {
            var partyRequest = (PartyInquiryByUniqueIdentifierRequest)request;
            return new List<PartyInquiryByUniqueIdentifierResponse>
            {
                new()
                {
                    Id = 8081654,
                    PartyId = 8081654,
                    NationalCode = partyRequest.NationalCode,
                    Name = "کاربر",
                    LastName = "تستی",
                    BirthYear = partyRequest.BirthYear,
                    BirthMonth = partyRequest.BirthMonth,
                    BirthDay = partyRequest.BirthDay
                }
            };
        };

        registry[typeof(BimegozarPoliciesInquiryRequest)] = _ =>
            new Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse();
    }

    private static string ResolveUsername(string? username) =>
        string.IsNullOrWhiteSpace(username) ? "mockuser" : username;

    private static string? FormatShamsi(short? year, byte? month, byte? day)
    {
        if (year == null || month == null || day == null)
            return null;

        return $"{year:D4}/{month:D2}/{day:D2}";
    }

    private static string? ExtractUsernameFromFilter(string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
            return null;

        var match = Regex.Match(filter, @"UserName\s+eq\s+'([^']+)'", RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100));
        return match.Success ? match.Groups[1].Value : null;
    }

}
