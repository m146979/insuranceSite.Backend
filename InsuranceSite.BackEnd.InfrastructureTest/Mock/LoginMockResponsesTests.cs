using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Corp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Infrastructure.Mock;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

using System.IdentityModel.Tokens.Jwt;
using System.Collections.ObjectModel;
using System.Security.Claims;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Mock
{
    public class LoginMockResponsesTests
    {
        private static (Dictionary<Type, Func<object, object>> Registry, LoginFlowMockService MockFlow) CreateRegistry()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = "0123456789abcdef0123456789abcdef",
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience",
                ["Authentication:SessionLifetimeMinutes"] = "60"
            }).Build();

            var cache = new Mock<ICacheService>();
            cache.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<string>>>(), It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<string>>, TimeSpan?>((_, factory, _) => factory());
            cache.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<Collection<int>>>>(), It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<Collection<int>>>, TimeSpan?>((_, factory, _) => factory());

            var mockFlow = new LoginFlowMockService(
                configuration, cache.Object, NullLogger<LoginFlowMockService>.Instance);

            var registry = new Dictionary<Type, Func<object, object>>();
            LoginMockResponses.Register(registry, mockFlow);
            return (registry, mockFlow);
        }

        [Fact]
        public void Register_RegistersAllExpectedRequestTypes()
        {
            var (registry, _) = CreateRegistry();

            var expected = new[]
            {
                typeof(LoginRequest), typeof(AppLoginRequest), typeof(ServiceJobLoginRequest),
                typeof(GetUserCorpRequest), typeof(LifePolicyInfoInquiryInsuredRequest), typeof(GetLoanInfoRequest),
                typeof(GetCommitmentsReportRequest), typeof(LoginUserPermissionRolesRequest),
                typeof(GetSessionsODataRequest), typeof(TokenVerificationRequest), typeof(TokenRequest),
                typeof(TokenValidationRequest), typeof(SendOtpToUserRequest), typeof(VerifyUserOtpCodeRequest),
                typeof(MyBimegozarCodesRequest), typeof(PartyInquiryByUniqueIdentifierRequest),
                typeof(BimegozarPoliciesInquiryRequest)
            };

            foreach (var type in expected)
                Assert.True(registry.ContainsKey(type), $"Missing handler for {type.Name}");
        }

        [Fact]
        public void LoginRequest_ReturnsMockUserWithResolvedUsername()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<LoginResponse>(registry[typeof(LoginRequest)](new LoginRequest { Username = "ali" }));

            Assert.Equal(LoginMockResponses.MockAuthToken, response.AuthenticationToken);
            Assert.Equal("ali", response.UserName);
            Assert.Equal("1", response.UserId);
            Assert.Equal("0", response.NeedChangePassword);
            Assert.False(string.IsNullOrEmpty(response.FarsiName));
        }

        [Fact]
        public void LoginRequest_BlankUsername_FallsBackToMockUser()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<LoginResponse>(registry[typeof(LoginRequest)](new LoginRequest { Username = " " }));

            Assert.Equal("mockuser", response.UserName);
        }

        [Fact]
        public void AppLoginRequest_ReturnsMockAppToken()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<AppLoginResponse>(registry[typeof(AppLoginRequest)](new AppLoginRequest()));

            Assert.Equal(LoginMockResponses.MockAppToken, response.AppToken);
        }

        [Fact]
        public void ServiceJobLoginRequest_ReturnsMockAuthToken()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<ServiceJobLoginResponse>(registry[typeof(ServiceJobLoginRequest)](new ServiceJobLoginRequest()));

            Assert.Equal(LoginMockResponses.MockAuthToken, response.AuthenticationToken);
        }

        [Fact]
        public void GetUserCorpRequest_ReturnsActiveCorp()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<UserCorpResponse>(registry[typeof(GetUserCorpRequest)](new GetUserCorpRequest()));

            Assert.Equal(1, response.Id);
            Assert.Equal(1, response.IsActive);
            Assert.True(response.IsAPIConsumer);
            Assert.True(response.IsAPIProvider);
        }

        [Fact]
        public void LifePolicyInfoInquiryInsuredRequest_ReturnsTwoInsuredPeople()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<LifePolicyInfoInquiryInsuredResponse>(
                registry[typeof(LifePolicyInfoInquiryInsuredRequest)](new LifePolicyInfoInquiryInsuredRequest()));

            Assert.Equal(2, response.InsuredPeople.Count);
            Assert.All(response.InsuredPeople, p => Assert.False(string.IsNullOrEmpty(p.FullName)));
        }

        [Fact]
        public void GetLoanInfoRequest_ReturnsLoanWithNotice()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<GetLoanInfoResponse>(
                registry[typeof(GetLoanInfoRequest)](new GetLoanInfoRequest()));

            Assert.Single(response.Loans);
            Assert.Single(response.LoanDebtorNotices);
            Assert.False(string.IsNullOrEmpty(response.PayerCustomerFullName));
        }

        [Fact]
        public void GetCommitmentsReportRequest_ReturnsPdfBytes()
        {
            var (registry, _) = CreateRegistry();
            var bytes = Assert.IsType<byte[]>(registry[typeof(GetCommitmentsReportRequest)](new GetCommitmentsReportRequest()));

            Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));
        }

        [Fact]
        public void LoginUserPermissionRolesRequest_ReturnsRoleWithAllPermissions()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<List<UserRolePermissionResponse>>(
                registry[typeof(LoginUserPermissionRolesRequest)](new LoginUserPermissionRolesRequest()));

            var role = Assert.Single(response);
            Assert.Equal("MockAdmin", role.Name);
            Assert.NotEmpty(role.FeaturePermissions);
        }

        [Fact]
        public void GetSessionsODataRequest_ExtractsUsernameFromFilter()
        {
            var (registry, _) = CreateRegistry();
            var request = new GetSessionsODataRequest { Filter = "UserName eq 'sara' and Status eq 1" };

            var response = Assert.IsType<List<SessionResponse>>(registry[typeof(GetSessionsODataRequest)](request));

            var session = Assert.Single(response);
            Assert.Equal("sara", session.UserName);
            Assert.Equal(1001, session.Id);
        }

        [Fact]
        public void GetSessionsODataRequest_BlankFilter_FallsBackToMockUser()
        {
            var (registry, _) = CreateRegistry();
            var request = new GetSessionsODataRequest { Filter = "" };

            var response = Assert.IsType<List<SessionResponse>>(registry[typeof(GetSessionsODataRequest)](request));

            Assert.Equal("mockuser", Assert.Single(response).UserName);
        }

        [Fact]
        public void TokenVerificationRequest_ReturnsUnit()
        {
            var (registry, _) = CreateRegistry();
            Assert.Equal(MediatR.Unit.Value, registry[typeof(TokenVerificationRequest)](new TokenVerificationRequest { EitToken = "mock-eit-token" }));
        }

        [Fact]
        public void SendOtpToUserRequest_ReturnsUnit()
        {
            var (registry, _) = CreateRegistry();
            Assert.Equal(MediatR.Unit.Value, registry[typeof(SendOtpToUserRequest)](new SendOtpToUserRequest { UserName = "user.a", CellPhoneNumber = "09120000000" }));
        }

        [Fact]
        public void TokenRequest_MintsJwtWithClaims()
        {
            var (registry, _) = CreateRegistry();
            var request = new TokenRequest
            {
                AuthenticationToken = "auth-token",
                AppToken = "app-token",
                UserName = "user.a",
                UserId = "42",
                CorpId = 7,
                CurrentSessionId = 1001
            };
            request.Roles.Add("admin");
            request.Features.Add(1);

            var response = Assert.IsType<TokenResponse>(registry[typeof(TokenRequest)](request));

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "42");
            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.UniqueName && c.Value == "user.a");
            Assert.Contains(jwt.Claims, c => c.Type == "corpId" && c.Value == "7");
            Assert.Contains(jwt.Claims, c => c.Type == "session_id" && c.Value == "1001");
            Assert.Contains(jwt.Claims, c => (c.Type == "role" || c.Type == ClaimTypes.Role) && c.Value == "admin");
        }

        [Fact]
        public void TokenRequest_WithoutOptionalClaims_OmitsThem()
        {
            var (registry, _) = CreateRegistry();
            var request = new TokenRequest
            {
                AuthenticationToken = "auth-token",
                AppToken = "app-token",
                UserName = "user.a",
                UserId = "42"
            };

            var response = Assert.IsType<TokenResponse>(registry[typeof(TokenRequest)](request));

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
            Assert.DoesNotContain(jwt.Claims, c => c.Type == "session_id");
            Assert.DoesNotContain(jwt.Claims, c => c.Type == ClaimTypes.Role);
        }

        [Fact]
        public void TokenValidationRequest_RoundTripsMockJwt()
        {
            var (registry, _) = CreateRegistry();

            var minted = Assert.IsType<TokenResponse>(registry[typeof(TokenRequest)](new TokenRequest
            {
                AuthenticationToken = "a", AppToken = "b", UserName = "user.a", UserId = "1"
            }));

            var validated = Assert.IsType<TokenValidationResponse>(
                registry[typeof(TokenValidationRequest)](new TokenValidationRequest { Token = minted.Token }));

            Assert.NotNull(validated.Token);
        }

        [Fact]
        public void VerifyUserOtpCodeRequest_CorrectCode_ReturnsTrue()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<VerifyUserOtpCodeResponse>(
                registry[typeof(VerifyUserOtpCodeRequest)](new VerifyUserOtpCodeRequest { UserName = "u", OtpCodeToVerify = "12345" }));

            Assert.True(response.Value);
        }

        [Fact]
        public void VerifyUserOtpCodeRequest_WrongCode_ReturnsFalse()
        {
            var (registry, _) = CreateRegistry();
            var response = Assert.IsType<VerifyUserOtpCodeResponse>(
                registry[typeof(VerifyUserOtpCodeRequest)](new VerifyUserOtpCodeRequest { UserName = "u", OtpCodeToVerify = "00000" }));

            Assert.False(response.Value);
        }

        [Fact]
        public void MyBimegozarCodesRequest_ReturnsCodesWithShamsiBirthDate()
        {
            var (registry, _) = CreateRegistry();
            var request = new MyBimegozarCodesRequest
            {
                PartyInquiry = new PartyInquiryByUniqueIdentifierRequest
                {
                    NationalCode = "0012345678",
                    BirthYear = 1370,
                    BirthMonth = 5,
                    BirthDay = 21
                }
            };

            var response = Assert.IsType<MyBimegozarCodesResponse>(registry[typeof(MyBimegozarCodesRequest)](request));

            Assert.Equal(2, response.BimegozarCodes.Count);
            Assert.All(response.BimegozarCodes, c => Assert.Equal("1370/05/21", c.BirthDate));
        }

        [Fact]
        public void MyBimegozarCodesRequest_MissingBirthDate_ReturnsNullBirthDate()
        {
            var (registry, _) = CreateRegistry();
            var request = new MyBimegozarCodesRequest
            {
                PartyInquiry = new PartyInquiryByUniqueIdentifierRequest { NationalCode = "0012345678" }
            };

            var response = Assert.IsType<MyBimegozarCodesResponse>(registry[typeof(MyBimegozarCodesRequest)](request));

            Assert.All(response.BimegozarCodes, c => Assert.Null(c.BirthDate));
        }

        [Fact]
        public void PartyInquiryByUniqueIdentifierRequest_EchoesRequestValues()
        {
            var (registry, _) = CreateRegistry();
            var request = new PartyInquiryByUniqueIdentifierRequest
            {
                NationalCode = "0012345678",
                BirthYear = 1370,
                BirthMonth = 5,
                BirthDay = 21
            };

            var response = Assert.IsType<List<PartyInquiryByUniqueIdentifierResponse>>(
                registry[typeof(PartyInquiryByUniqueIdentifierRequest)](request));

            var party = Assert.Single(response);
            Assert.Equal("0012345678", party.NationalCode);
            Assert.Equal((short)1370, party.BirthYear);
            Assert.Equal((byte)5, party.BirthMonth);
            Assert.Equal((byte)21, party.BirthDay);
        }

        [Fact]
        public void BimegozarPoliciesInquiryRequest_ReturnsEmptyResponse()
        {
            var (registry, _) = CreateRegistry();
            var response = registry[typeof(BimegozarPoliciesInquiryRequest)](new BimegozarPoliciesInquiryRequest());

            Assert.IsType<Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse>(response);
        }
    }
}
