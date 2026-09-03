using MediatR;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Services.EitUser;
using InsuranceSite.BackEnd.Versions.v1.Controllers.EitUser;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers.UserMap;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _userService = new();
        private readonly Mock<IAuthHeadersAccessor> _authHeaders = new();
        private readonly UserController _sut;

        public UserControllerTests()
        {
            _sut = new UserController(
                _userService.Object,
                _authHeaders.Object,
                new Mock<IMediator>().Object,
                new Mock<IMapper>().Object);
        }

        private void SetCorpId(string? corpId) => _authHeaders.Setup(a => a.GetCorpId()).Returns(corpId);

        [Fact]
        public async Task SendPasswordRecovery_WithMobile_SendsRecovery()
        {
            _userService.Setup(u => u.GetApiUserInfo(7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers.CorpUserResponse { UserId = 7, MobileNo = "09120000000" });

            await _sut.SendPasswordRecovery(7, "user.a", CancellationToken.None);

            _userService.Verify(u => u.SendPasswordOtpRecovery("user.a", "09120000000", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SendPasswordRecovery_WithoutMobile_ThrowsBadHttpRequest()
        {
            _userService.Setup(u => u.GetApiUserInfo(7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers.CorpUserResponse { UserId = 7, MobileNo = null });

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _sut.SendPasswordRecovery(7, "user.a", CancellationToken.None));
        }

        [Fact]
        public async Task GetEitUserInfo_InvalidCorpId_ReturnsBadRequest()
        {
            SetCorpId(" ");

            var result = await _sut.GetEitUserInfo(7, null, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetEitUserInfo_UserFound_ReturnsOk()
        {
            SetCorpId("3");
            _userService.Setup(u => u.GetUserInfoAsync(7, 3, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CorpUserInfoResponseDto { UserId = 7 });

            var result = await _sut.GetEitUserInfo(7, null, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetEitUserInfo_UserMissing_ReturnsNotFound()
        {
            SetCorpId("3");
            _userService.Setup(u => u.GetUserInfoAsync(7, 3, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync((CorpUserInfoResponseDto?)null);

            var result = await _sut.GetEitUserInfo(7, null, CancellationToken.None);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetUsers_UsersExist_ReturnsOk()
        {
            SetCorpId("3");
            _userService.Setup(u => u.GetAllUsersAsync(3, It.IsAny<CancellationToken>()))
                .ReturnsAsync([new CorpUserResponseDto { UserId = 7 }]);

            var result = await _sut.GetUsers(CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetUsers_NoUsers_ReturnsNotFound()
        {
            SetCorpId("3");
            _userService.Setup(u => u.GetAllUsersAsync(3, It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            var result = await _sut.GetUsers(CancellationToken.None);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task ChangePassword_CallsService_ReturnsOk()
        {
            var dto = new ChangePasswordRequestDto { OldPassword = "old", NewPassword = "new" };

            var result = await _sut.ChangePassword(dto, CancellationToken.None);

            _userService.Verify(u => u.ChangeUserPasswordAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task CreateUser_ReturnsOkWithResult()
        {
            var dto = new CreateUserRequestDto { UserName = "new.user", Password = "p", RePassword = "p", AppId = 90 };
            _userService.Setup(u => u.CreateUserAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateUserResponseDto { UserId = 1, UserName = "new.user" });

            var result = await _sut.CreateUser(dto, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<CreateUserResponseDto>(ok.Value);
            Assert.Equal("new.user", body.UserName);
        }

        [Fact]
        public async Task GetUserKinds_ReturnsOk()
        {
            var dto = new UserKindsRequestDto();
            _userService.Setup(u => u.GetUserKindsAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync([new UserKindResponseDto { Id = 5 }]);

            var result = await _sut.GetUserKinds(dto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task PostUserMap_InvalidCorpId_ReturnsBadRequest()
        {
            SetCorpId(null);

            var result = await _sut.PostUserMap(7, new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "u", ProviderPassword = "p" }, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PostUserMap_Valid_ReturnsOk()
        {
            SetCorpId("3");
            var dto = new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "u", ProviderPassword = "p" };
            _userService.Setup(u => u.AddUserMapAsync(7, 3, dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapSubmissionResponseDto { Id = 42 });

            var result = await _sut.PostUserMap(7, dto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUserMap_Valid_ReturnsOk()
        {
            SetCorpId("3");
            var dto = new UserMapUpdateRequestDto { ProviderPassword = "p", IsActive = 1 };
            _userService.Setup(u => u.UpdateUserMapAsync(7, 42, 3, dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapUpdateResponseDto { Id = 42 });

            var result = await _sut.UpdateUserMap(7, 42, dto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetUserMaps_Valid_ReturnsOk()
        {
            SetCorpId("3");
            _userService.Setup(u => u.GetUserMapsAsync(7, "user.a", 3, It.IsAny<CancellationToken>()))
                .ReturnsAsync([new UserMapBaseResponseDto { Id = 1 }]);

            var result = await _sut.GetUserMaps(7, "user.a", CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task SendOtp_UsernameMismatch_ReturnsBadRequest()
        {
            var dto = new SendOtpRequestDto { UserName = "other.user", CellPhoneNumber = "09120000000" };

            var result = await _sut.SendOtp("user.a", dto, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task SendOtp_MatchingUsername_SendsOtp()
        {
            var dto = new SendOtpRequestDto { UserName = "user.a", CellPhoneNumber = "09120000000" };

            var result = await _sut.SendOtp("user.a", dto, CancellationToken.None);

            _userService.Verify(u => u.SendOtpToUserAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUserWithOtp_UsernameMismatch_ReturnsBadRequest()
        {
            var dto = new UserUpdateWithOtpDto { UserName = "other.user", OtpCodeToVerify = "1" };

            var result = await _sut.UpdateUserWithOtpVerification("user.a", dto, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUserWithOtp_MatchingUsername_ReturnsOk()
        {
            var dto = new UserUpdateWithOtpDto { UserName = "user.a", OtpCodeToVerify = "12345" };
            _userService.Setup(u => u.VerifyOtpAndUpdateUserAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo.UserEditResponse { UserId = 7 });

            var result = await _sut.UpdateUserWithOtpVerification("user.a", dto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetAuthenticationLogHistory_ReturnsOk()
        {
            _userService.Setup(u => u.GetAuthenticationLogHistoryAsync("user.a", It.IsAny<CancellationToken>()))
                .ReturnsAsync([new SessionResponseDto { Id = 1, UserName = "user.a" }]);

            var result = await _sut.GetAuthenticationLogHistory("user.a", CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
