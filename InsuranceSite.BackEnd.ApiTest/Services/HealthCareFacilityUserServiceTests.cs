using MediatR;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Moq;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers.UserMap;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Services
{
    public class HealthCareFacilityUserServiceTests
    {
        private readonly Mock<IMediator> _mediator = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly HealthCareFacilityUserService _sut;

        public HealthCareFacilityUserServiceTests()
        {
            _sut = new HealthCareFacilityUserService(_mediator.Object, _mapper.Object);
        }

        private void SetupFacilityUser(int userId, string? cellphone = "09120000000")
        {
            _mediator.Setup(m => m.Send<List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility.HealthCareFacilityUserResponse>>(
                    It.IsAny<HealthCareFacilityUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                [
                    new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility.HealthCareFacilityUserResponse
                    {
                        UserId = userId,
                        CellphoneNumber = cellphone
                    }
                ]);
        }

        [Fact]
        public async Task SendPasswordRecoveryTokenAsync_WithMobile_SendsRecovery()
        {
            SetupFacilityUser(7);

            await _sut.SendPasswordRecoveryTokenAsync(3, 5, 7, "user.a", CancellationToken.None);

            _mediator.Verify(m => m.Send(
                It.Is<SendPasswordRecoveryToUserRequest>(r => r.UserName == "user.a" && r.MobileNo == "09120000000"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SendPasswordRecoveryTokenAsync_WithoutMobile_Throws()
        {
            SetupFacilityUser(7, cellphone: null);

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _sut.SendPasswordRecoveryTokenAsync(3, 5, 7, "user.a", CancellationToken.None));
        }

        [Fact]
        public async Task SendPasswordRecoveryTokenAsync_UserMissing_Throws()
        {
            _mediator.Setup(m => m.Send<List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility.HealthCareFacilityUserResponse>>(
                    It.IsAny<HealthCareFacilityUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _sut.SendPasswordRecoveryTokenAsync(3, 5, 99, "user.a", CancellationToken.None));
        }

        [Fact]
        public async Task AddUserMapAsync_UserExists_SubmitsMap()
        {
            SetupFacilityUser(7);
            _mapper.Setup(m => m.Map<UserMapSubmissionRequest>(It.IsAny<UserMapSubmissionRequestDto>()))
                .Returns((UserMapSubmissionRequestDto src) => new UserMapSubmissionRequest
                {
                    APIUserId = src.APIUserId,
                    ProviderUserName = src.ProviderUserName,
                    ProviderPassword = src.ProviderPassword
                });
            _mediator.Setup(m => m.Send<UserMapSubmissionResponse>(It.IsAny<UserMapSubmissionRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UserMapSubmissionResponse { Id = 88 });
            _mapper.Setup(m => m.Map<UserMapSubmissionResponseDto>(It.IsAny<UserMapSubmissionResponse>()))
                .Returns((UserMapSubmissionResponse src) => new UserMapSubmissionResponseDto { Id = src.Id });
            _mediator.Setup(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            var dto = new UserMapSubmissionRequestDto { APIUserId = 7, ProviderUserName = "u", ProviderPassword = "p" };
            var result = await _sut.AddUserMapAsync(3, 5, 7, dto, CancellationToken.None);

            Assert.Equal(88, result.Id);
        }

        [Fact]
        public async Task AddUserMapAsync_UserMissing_Throws()
        {
            _mediator.Setup(m => m.Send<List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility.HealthCareFacilityUserResponse>>(
                    It.IsAny<HealthCareFacilityUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _sut.AddUserMapAsync(3, 5, 99, new UserMapSubmissionRequestDto { APIUserId = 1, ProviderUserName = "u", ProviderPassword = "p" }, CancellationToken.None));
        }

        [Fact]
        public async Task AddUserMapAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.AddUserMapAsync(3, 5, 7, null!, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateUserMapAsync_UserExists_UpdatesMap()
        {
            SetupFacilityUser(7);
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
            _mediator.Setup(m => m.Send<List<CorpUserResponse>>(It.IsAny<CorpUsersRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            var dto = new UserMapUpdateRequestDto { ProviderPassword = "p", IsActive = 1 };
            var result = await _sut.UpdateUserMapAsync(3, 5, 7, 42, dto, CancellationToken.None);

            Assert.Equal(42, result.Id);
            _mediator.Verify(m => m.Send<UserMapUpdateResponse>(
                It.Is<UserMapUpdateRequest>(r => r.UserMapId == 42 && r.CorpId == (short)3),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetUserMapsAsync_FiltersByCorp()
        {
            SetupFacilityUser(7);
            _mediator.Setup(m => m.Send<List<UserMapBaseResponse>>(It.IsAny<UserMapGetRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                [
                    new UserMapBaseResponse { Id = 1, ProviderId = 3, APIUserId = 7 },
                    new UserMapBaseResponse { Id = 2, ProviderId = 9, APIUserId = 7 }
                ]);
            _mapper.Setup(m => m.Map<List<UserMapBaseResponseDto>>(It.IsAny<List<UserMapBaseResponse>>()))
                .Returns((List<UserMapBaseResponse> src) => src.Select(x => new UserMapBaseResponseDto { Id = x.Id, ProviderId = x.ProviderId }).ToList());

            var result = await _sut.GetUserMapsAsync(3, 5, 7, "user.a", CancellationToken.None);

            var map = Assert.Single(result);
            Assert.Equal(3, map.ProviderId);
        }
    }
}
