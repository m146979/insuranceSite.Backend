using MediatR;
using MapsterMapper;
using Microsoft.Extensions.Caching.Memory;
using Moq;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;
using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers.UserMap;

using Microsoft.AspNetCore.Http;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IMediator> _mediator = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly MemoryCache _cache = new(new MemoryCacheOptions());
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _sut = new UserService(_mediator.Object, _mapper.Object, _cache);
        }

        private static CorpUserResponse CorpUser(
            int userId = 7,
            string userName = "user.a",
            byte isActive = 1,
            int appInfoId = 10,
            int developerCorp = 3) =>
            new()
            {
                UserId = userId,
                UserName = userName,
                IsActive = isActive,
                AppInfoId = appInfoId,
                DeveloperCorp = developerCorp
            };

        private static List<ProviderAppBaseInfoResponse> AppList(params (int Id, string Caption, short? DeveloperCorp)[] apps) =>
            apps.Select(a => new ProviderAppBaseInfoResponse { Id = a.Id, Caption = a.Caption, DeveloperCorp = a.DeveloperCorp })
                .ToList();

        private void SetupCorpUsers(List<CorpUserResponse> users) =>
            _mediator.Setup(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(users);

        private void SetupCorpUser(List<CorpUserResponse> users) =>
            _mediator.Setup(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUserRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(users);

        private void SetupAppInfo(List<ProviderAppBaseInfoResponse> apps) =>
            _mediator.Setup(m => m.Send<List<ProviderAppBaseInfoResponse>>(It.IsAny<ProviderAppBaseInfoRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(apps);

        private void SetupCorpName(string title = "Corp X") =>
            _mediator.Setup(m => m.Send<List<DeveloperCorpApiResponse>>(It.IsAny<GetDeveloperCorpsRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new DeveloperCorpApiResponse { Id = 3, Title = title }]);

        private void SetupMappedUserDtos(List<CorpUserResponse> source)
        {
            _mapper.Setup(m => m.Map<List<CorpUserResponseDto>>(It.IsAny<List<CorpUserResponse>>()))
                .Returns((List<CorpUserResponse> src) => src.Select(u => new CorpUserResponseDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    AppInfoId = u.AppInfoId,
                    IsActive = u.IsActive == 1,
                    DeveloperCorp = u.DeveloperCorp
                }).ToList());
        }

        // --- GetAllUsersAsync ---

        [Fact]
        public async Task GetAllUsersAsync_WithUsersAndApps_ReturnsUsersWithCorpNameAndMobile()
        {
            var users = new List<CorpUserResponse> { CorpUser() };
            SetupCorpUsers(users);
            SetupAppInfo(AppList((10, "App10", 3)));
            SetupCorpName("Bimeh Corp");
            SetupMappedUserDtos(users);
            _mediator.Setup(m => m.Send<CoveredUserMobileNoResponse>(It.IsAny<CoveredUserMobileNoRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CoveredUserMobileNoResponse { CoveredMobileNo = "09120000000" });

            var result = await _sut.GetAllUsersAsync(3, CancellationToken.None);

            var user = Assert.Single(result);
            Assert.Equal("Bimeh Corp", user.CorpName);
            Assert.Equal("App10", user.AppInfoName);
            Assert.Equal("09120000000", user.MobileNo);
        }

        [Fact]
        public async Task GetAllUsersAsync_NoUsers_ReturnsEmptyList()
        {
            SetupCorpUsers([]);
            SetupAppInfo(AppList((10, "App10", 3)));

            var result = await _sut.GetAllUsersAsync(3, CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllUsersAsync_NoApps_ReturnsEmptyList()
        {
            SetupCorpUsers([CorpUser()]);
            SetupAppInfo([]);

            var result = await _sut.GetAllUsersAsync(3, CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllUsersAsync_Cached_ReturnsWithoutMediatorCall()
        {
            var cached = new List<CorpUserResponseDto> { new() { UserName = "cached.user" } };
            _cache.Set("users-3", cached);

            var result = await _sut.GetAllUsersAsync(3, CancellationToken.None);

            Assert.Single(result);
            _mediator.Verify(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUsersRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // --- GetAllUsersBasicInfoAsync ---

        [Fact]
        public async Task GetAllUsersBasicInfoAsync_WithUsers_ReturnsList()
        {
            var users = new List<CorpUserResponse> { CorpUser() };
            SetupCorpUsers(users);
            SetupAppInfo(AppList((10, "App10", 3)));
            SetupMappedUserDtos(users);

            var result = await _sut.GetAllUsersBasicInfoAsync(3, CancellationToken.None);

            var user = Assert.Single(result);
            Assert.Equal("App10", user.AppInfoName);
        }

        [Fact]
        public async Task GetAllUsersBasicInfoAsync_NoUsers_ReturnsEmptyList()
        {
            SetupCorpUsers([]);
            SetupAppInfo(AppList((10, "App10", 3)));

            var result = await _sut.GetAllUsersBasicInfoAsync(3, CancellationToken.None);

            Assert.Empty(result);
        }

        // --- GetUserInfo / GetApiUserInfo ---

        [Fact]
        public async Task GetUserInfo_ActiveApiInsightUser_ReturnsUser()
        {
            // AppConstants.ApiInsightAppId == 90
            SetupCorpUser([CorpUser(appInfoId: 90, isActive: 1)]);

            var result = await _sut.GetUserInfo(7, CancellationToken.None);

            Assert.Equal(7, result.UserId);
        }

        [Fact]
        public async Task GetUserInfo_NoMatchingUser_ThrowsBadHttpRequest()
        {
            SetupCorpUser([CorpUser(appInfoId: 99)]);

            await Assert.ThrowsAsync<BadHttpRequestException>(() => _sut.GetUserInfo(7, CancellationToken.None));
        }

        [Fact]
        public async Task GetApiUserInfo_ActiveUser_ReturnsUser()
        {
            SetupCorpUser([CorpUser(appInfoId: 99, isActive: 1)]);

            var result = await _sut.GetApiUserInfo(7, CancellationToken.None);

            Assert.Equal(7, result.UserId);
        }

        [Fact]
        public async Task GetApiUserInfo_NoneActive_ThrowsBadHttpRequest()
        {
            SetupCorpUser([CorpUser(isActive: 0)]);

            await Assert.ThrowsAsync<BadHttpRequestException>(() => _sut.GetApiUserInfo(7, CancellationToken.None));
        }

        // --- GetUserInfoAsync ---

        [Fact]
        public async Task GetUserInfoAsync_WithoutAppInfoId_PrefersActiveUser()
        {
            SetupCorpUser([
                CorpUser(userName: "inactive.user", isActive: 0, developerCorp: 3),
                CorpUser(userName: "active.user", isActive: 1, developerCorp: 3)
            ]);
            SetupAppInfo(AppList((10, "App10", 3)));
            SetupCorpName("Corp X");
            _mapper.Setup(m => m.Map<CorpUserInfoResponseDto>(It.IsAny<CorpUserResponse>()))
                .Returns((CorpUserResponse src) => new CorpUserInfoResponseDto
                {
                    UserId = src.UserId,
                    UserName = src.UserName,
                    AppInfoId = src.AppInfoId,
                    IsActive = src.IsActive == 1
                });
            _mediator.Setup(m => m.Send<CoveredUserMobileNoResponse>(It.IsAny<CoveredUserMobileNoRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("mobile lookup failed"));

            var result = await _sut.GetUserInfoAsync(7, 3, null, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("active.user", result!.UserName);
            Assert.Equal("Corp X", result.DeveloperCorpName);
            Assert.Null(result.MobileNo); // mobile lookup failed -> stays null
        }

        [Fact]
        public async Task GetUserInfoAsync_WithAppInfoId_MatchesThatApp()
        {
            SetupCorpUser([
                CorpUser(userName: "other.app.user", isActive: 1, appInfoId: 11),
                CorpUser(userName: "wanted.app.user", isActive: 1, appInfoId: 12)
            ]);
            SetupAppInfo(AppList((11, "App11", 3), (12, "App12", 3)));
            SetupCorpName("Corp X");
            _mapper.Setup(m => m.Map<CorpUserInfoResponseDto>(It.IsAny<CorpUserResponse>()))
                .Returns((CorpUserResponse src) => new CorpUserInfoResponseDto
                {
                    UserId = src.UserId,
                    UserName = src.UserName,
                    AppInfoId = src.AppInfoId,
                    IsActive = src.IsActive == 1
                });

            var result = await _sut.GetUserInfoAsync(7, 3, 12, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("wanted.app.user", result!.UserName);
        }

        [Fact]
        public async Task GetUserInfoAsync_NoUsers_ReturnsNull()
        {
            SetupCorpUser([]);

            var result = await _sut.GetUserInfoAsync(7, 3, null, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserInfoAsync_NoValidApps_ReturnsNull()
        {
            SetupCorpUser([CorpUser()]);
            SetupAppInfo(AppList((10, "App10", 0))); // DeveloperCorp == 0 -> filtered out

            var result = await _sut.GetUserInfoAsync(7, 3, null, CancellationToken.None);

            Assert.Null(result);
        }

        // --- password / otp passthroughs ---

        [Fact]
        public async Task SendPasswordOtpRecovery_SendsRequestWithUsernameAndMobile()
        {
            await _sut.SendPasswordOtpRecovery("user.a", "09121112233", CancellationToken.None);

            _mediator.Verify(m => m.Send(
                It.Is<SendPasswordRecoveryToUserRequest>(r => r.UserName == "user.a" && r.MobileNo == "09121112233"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ChangeUserPasswordAsync_SendsCommand()
        {
            var dto = new ChangePasswordRequestDto { OldPassword = "old", NewPassword = "new" };

            await _sut.ChangeUserPasswordAsync(dto, CancellationToken.None);

            _mediator.Verify(m => m.Send(
                It.Is<ChangePasswordRequest>(r => r.OldPassword == "old" && r.NewPassword == "new"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ChangeUserPasswordAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.ChangeUserPasswordAsync(null!, CancellationToken.None));
        }

        // --- CreateUser / UserKinds ---

        [Fact]
        public async Task CreateUserAsync_MapsRequestAndResponse()
        {
            var dto = new CreateUserRequestDto { UserName = "new.user", Password = "p", RePassword = "p", AppId = 10 };
            _mapper.Setup(m => m.Map<CreateUserRequest>(dto)).Returns(new CreateUserRequest
            {
                UserName = "new.user",
                UserPassword = "p",
                RePassword = "p",
                AppId = 10
            });
            _mediator.Setup(m => m.Send<CreateUserResponse>(It.IsAny<CreateUserRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateUserResponse { UserId = 1, UserName = "new.user" });
            _mapper.Setup(m => m.Map<CreateUserResponseDto>(It.IsAny<CreateUserResponse>()))
                .Returns((CreateUserResponse src) => new CreateUserResponseDto { UserId = src.UserId, UserName = src.UserName });

            var result = await _sut.CreateUserAsync(dto, CancellationToken.None);

            Assert.Equal("new.user", result.UserName);
        }

        [Fact]
        public async Task GetUserKindsAsync_MapsRequestAndResponse()
        {
            var dto = new UserKindsRequestDto();
            _mapper.Setup(m => m.Map<UserKindsRequest>(dto)).Returns(new UserKindsRequest());
            _mediator.Setup(m => m.Send<List<UserKindResponse>>(It.IsAny<UserKindsRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new UserKindResponse { Id = 5, Name = "admin" }]);
            _mapper.Setup(m => m.Map<List<UserKindResponseDto>>(It.IsAny<List<UserKindResponse>>()))
                .Returns((List<UserKindResponse> src) => src.Select(k => new UserKindResponseDto { Id = k.Id, Name = k.Name }).ToList());

            var result = await _sut.GetUserKindsAsync(dto, CancellationToken.None);

            var kind = Assert.Single(result);
            Assert.Equal(5, kind.Id);
        }

        // --- UserMaps ---

        [Fact]
        public async Task AddUserMapAsync_UserExists_SubmitsMapWithCorpId()
        {
            SetupCorpUser([CorpUser()]); // user exists
            _mapper.Setup(m => m.Map<UserMapSubmissionRequest>(It.IsAny<UserMapSubmissionRequestDto>()))
                .Returns((UserMapSubmissionRequestDto src) => new UserMapSubmissionRequest
                {
                    APIUserId = src.APIUserId,
                    ProviderUserName = src.ProviderUserName,
                    ProviderPassword = src.ProviderPassword
                });
            _mediator.Setup(m => m.Send<UserMapSubmissionResponse>(It.IsAny<UserMapSubmissionRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapSubmissionResponse { Id = 99 });
            _mapper.Setup(m => m.Map<UserMapSubmissionResponseDto>(It.IsAny<UserMapSubmissionResponse>()))
                .Returns((UserMapSubmissionResponse src) => new UserMapSubmissionResponseDto { Id = src.Id });
            _mediator.Setup(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]); // corp 0 (EITSupport) empty -> no secondary mapping

            var dto = new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "p.user", ProviderPassword = "p.pass" };
            var result = await _sut.AddUserMapAsync(7, 3, dto, CancellationToken.None);

            Assert.Equal(99, result.Id);
            _mediator.Verify(m => m.Send<UserMapSubmissionResponse>(
                It.Is<UserMapSubmissionRequest>(r => r.ProviderId == (short)3 && r.APIUserId == 7),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddUserMapAsync_UserMissing_Throws()
        {
            SetupCorpUser([]); // user does NOT exist

            var dto = new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "p.user", ProviderPassword = "p.pass" };
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _sut.AddUserMapAsync(7, 3, dto, CancellationToken.None));
        }

        [Fact]
        public async Task AddUserMapAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.AddUserMapAsync(7, 3, null!, CancellationToken.None));
        }

        [Fact]
        public async Task AddUserMapAsync_EitSupportUserExists_AlsoMapsSupportUser()
        {
            SetupCorpUser([CorpUser()]); // primary validation
            _mapper.Setup(m => m.Map<UserMapSubmissionRequest>(It.IsAny<UserMapSubmissionRequestDto>()))
                .Returns((UserMapSubmissionRequestDto src) => new UserMapSubmissionRequest
                {
                    APIUserId = src.APIUserId,
                    ProviderUserName = src.ProviderUserName,
                    ProviderPassword = src.ProviderPassword
                });
            _mediator.Setup(m => m.Send<UserMapSubmissionResponse>(It.IsAny<UserMapSubmissionRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapSubmissionResponse { Id = 99 });
            _mapper.Setup(m => m.Map<UserMapSubmissionResponseDto>(It.IsAny<UserMapSubmissionResponse>()))
                .Returns((UserMapSubmissionResponse src) => new UserMapSubmissionResponseDto { Id = src.Id });
            // corp 0 contains the EITSupport user
            SetupCorpUsers([CorpUser(userId: 500, userName: "EITSupport")]);

            var dto = new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "p.user", ProviderPassword = "p.pass" };
            await _sut.AddUserMapAsync(7, 3, dto, CancellationToken.None);

            _mediator.Verify(m => m.Send<UserMapSubmissionResponse>(
                It.Is<UserMapSubmissionRequest>(r => r.APIUserId == 500 && r.IsActive == 1 && r.ProviderId == (short)3),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserMapAsync_UserExists_UpdatesPrimaryAndSupportMap()
        {
            SetupCorpUser([CorpUser()]); // primary validation
            _mapper.Setup(m => m.Map<UserMapUpdateRequest>(It.IsAny<UserMapUpdateRequestDto>()))
                .Returns((UserMapUpdateRequestDto src) => new UserMapUpdateRequest
                {
                    ProviderPassword = src.ProviderPassword,
                    IsActive = src.IsActive
                });
            _mediator.Setup(m => m.Send<UserMapUpdateResponse>(It.IsAny<UserMapUpdateRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapUpdateResponse { Id = 42 });
            _mapper.Setup(m => m.Map<UserMapUpdateResponseDto>(It.IsAny<UserMapUpdateResponse>()))
                .Returns((UserMapUpdateResponse src) => new UserMapUpdateResponseDto { Id = src.Id });
            SetupCorpUsers([CorpUser(userId: 500, userName: "EITSupport")]); // EITSupport resolution
            _mediator.Setup(m => m.Send<List<UserMapBaseResponse>>(It.IsAny<UserMapGetRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new UserMapBaseResponse { Id = 77, ProviderId = 3, APIUserId = 500 }]);

            var dto = new UserMapUpdateRequestDto { ProviderPassword = "updated", IsActive = 1 };
            var result = await _sut.UpdateUserMapAsync(7, 42, 3, dto, CancellationToken.None);

            Assert.Equal(42, result.Id);
            _mediator.Verify(m => m.Send<UserMapUpdateResponse>(
                It.Is<UserMapUpdateRequest>(r => r.UserMapId == 42 && r.CorpId == 3 && r.ProviderPassword == "updated"),
                It.IsAny<CancellationToken>()), Times.Once);
            _mediator.Verify(m => m.Send<UserMapUpdateResponse>(
                It.Is<UserMapUpdateRequest>(r => r.UserMapId == 77),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserMapAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.UpdateUserMapAsync(7, 42, 3, null!, CancellationToken.None));
        }

        [Fact]
        public async Task GetUserMapsAsync_FiltersByLoggedInCorp()
        {
            SetupCorpUser([CorpUser()]);
            _mediator.Setup(m => m.Send<List<UserMapBaseResponse>>(It.IsAny<UserMapGetRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([
                    new UserMapBaseResponse { Id = 1, ProviderId = 3, APIUserId = 7 },
                    new UserMapBaseResponse { Id = 2, ProviderId = 9, APIUserId = 7 }
                ]);
            _mapper.Setup(m => m.Map<List<UserMapBaseResponseDto>>(It.IsAny<List<UserMapBaseResponse>>()))
                .Returns((List<UserMapBaseResponse> src) => src.Select(x => new UserMapBaseResponseDto { Id = x.Id, ProviderId = x.ProviderId }).ToList());

            var result = await _sut.GetUserMapsAsync(7, "user.a", 3, CancellationToken.None);

            var map = Assert.Single(result);
            Assert.Equal(3, map.ProviderId);
        }

        [Fact]
        public async Task GetUserMapsAsync_UserMissing_Throws()
        {
            SetupCorpUser([]);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _sut.GetUserMapsAsync(7, "user.a", 3, CancellationToken.None));
        }

        [Fact]
        public async Task GetUserMapsAsync_UserExistenceCached_SkipsLookup()
        {
            _cache.Set("userExists-7", true);
            _mediator.Setup(m => m.Send<List<UserMapBaseResponse>>(It.IsAny<UserMapGetRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);
            _mapper.Setup(m => m.Map<List<UserMapBaseResponseDto>>(It.IsAny<List<UserMapBaseResponse>>()))
                .Returns([]);

            var result = await _sut.GetUserMapsAsync(7, "user.a", 3, CancellationToken.None);

            Assert.Empty(result);
            _mediator.Verify(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUserRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUserMapAsync_SupportMapMissing_UpdatesPrimaryOnly()
        {
            SetupCorpUser([CorpUser()]); // primary validation
            _mapper.Setup(m => m.Map<UserMapUpdateRequest>(It.IsAny<UserMapUpdateRequestDto>()))
                .Returns((UserMapUpdateRequestDto src) => new UserMapUpdateRequest
                {
                    ProviderPassword = src.ProviderPassword,
                    IsActive = src.IsActive
                });
            _mediator.Setup(m => m.Send<UserMapUpdateResponse>(It.IsAny<UserMapUpdateRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapUpdateResponse { Id = 42 });
            _mapper.Setup(m => m.Map<UserMapUpdateResponseDto>(It.IsAny<UserMapUpdateResponse>()))
                .Returns((UserMapUpdateResponse src) => new UserMapUpdateResponseDto { Id = src.Id });
            SetupCorpUsers([CorpUser(userId: 500, userName: "EITSupport")]); // EITSupport resolves
            _mediator.Setup(m => m.Send<List<UserMapBaseResponse>>(It.IsAny<UserMapGetRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]); // no maps for the corp -> no secondary update

            var dto = new UserMapUpdateRequestDto { ProviderPassword = "updated", IsActive = 1 };
            await _sut.UpdateUserMapAsync(7, 42, 3, dto, CancellationToken.None);

            _mediator.Verify(m => m.Send<UserMapUpdateResponse>(
                It.Is<UserMapUpdateRequest>(r => r.UserMapId == 77),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        // --- OTP update flow ---

        [Fact]
        public async Task SendOtpToUserAsync_SendsRequest()
        {
            var dto = new SendOtpRequestDto { UserName = "user.a", CellPhoneNumber = "09120000000" };

            await _sut.SendOtpToUserAsync(dto, CancellationToken.None);

            _mediator.Verify(m => m.Send(
                It.Is<SendOtpToUserRequest>(r => r.UserName == "user.a" && r.CellPhoneNumber == "09120000000"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task VerifyOtpAndUpdateUserAsync_NoContactInfo_Throws()
        {
            var dto = new UserUpdateWithOtpDto { UserName = "user.a", OtpCodeToVerify = "" };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _sut.VerifyOtpAndUpdateUserAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task VerifyOtpAndUpdateUserAsync_PhoneWithoutOtp_Throws()
        {
            var dto = new UserUpdateWithOtpDto
            {
                UserName = "user.a",
                OtpCodeToVerify = "",
                UpdateInfo = new UserUpdateInfo { CellphoneNumber = "09120000000" }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _sut.VerifyOtpAndUpdateUserAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task VerifyOtpAndUpdateUserAsync_InvalidOtp_Throws()
        {
            _mediator.Setup(m => m.Send<VerifyUserOtpCodeResponse>(It.IsAny<VerifyUserOtpCodeRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new VerifyUserOtpCodeResponse { Value = false });
            var dto = new UserUpdateWithOtpDto
            {
                UserName = "user.a",
                OtpCodeToVerify = "wrong",
                UpdateInfo = new UserUpdateInfo { CellphoneNumber = "09120000000" }
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _sut.VerifyOtpAndUpdateUserAsync(dto, CancellationToken.None));
        }

        [Fact]
        public async Task VerifyOtpAndUpdateUserAsync_ValidOtp_UpdatesUser()
        {
            _mediator.Setup(m => m.Send<VerifyUserOtpCodeResponse>(It.IsAny<VerifyUserOtpCodeRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new VerifyUserOtpCodeResponse { Value = true });
            _mediator.Setup(m => m.Send<UserEditResponse>(It.IsAny<UserEditRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserEditResponse { UserId = 7, CellphoneNumber = "09120000000" });
            var dto = new UserUpdateWithOtpDto
            {
                UserName = "user.a",
                OtpCodeToVerify = "12345",
                UpdateInfo = new UserUpdateInfo { CellphoneNumber = "09120000000" }
            };

            var result = await _sut.VerifyOtpAndUpdateUserAsync(dto, CancellationToken.None);

            Assert.Equal(7, result.UserId);
        }

        // --- auth log history ---

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("bad name!")]
        [InlineData("user'; drop")]
        public async Task GetAuthenticationLogHistoryAsync_InvalidUsername_Throws(string username)
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _sut.GetAuthenticationLogHistoryAsync(username, CancellationToken.None));
        }

        [Fact]
        public async Task GetAuthenticationLogHistoryAsync_ValidUsername_ReturnsSessions()
        {
            _mediator.Setup(m => m.Send<List<SessionResponse>>(It.IsAny<GetSessionsODataRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new SessionResponse { Id = 1, UserName = "user.a", IP = "127.0.0.1" }]);
            _mapper.Setup(m => m.Map<List<SessionResponseDto>>(It.IsAny<List<SessionResponse>>()))
                .Returns((List<SessionResponse> src) => src.Select(s => new SessionResponseDto { Id = s.Id, UserName = s.UserName }).ToList());

            var result = await _sut.GetAuthenticationLogHistoryAsync("user.a", CancellationToken.None);

            var session = Assert.Single(result);
            Assert.Equal("user.a", session.UserName);
            _mediator.Verify(m => m.Send<List<SessionResponse>>(
                It.Is<GetSessionsODataRequest>(r => r.Filter!.Contains("user.a", StringComparison.Ordinal)),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
