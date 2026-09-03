using InsuranceSite.BackEnd.Api.Controllers;
using InsuranceSite.BackEnd.Application.Models;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.Services.Authentication;
using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Common.Exceptions;

using MediatR;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Controllers
{
    public class SessionsControllerTests
    {
        private readonly Mock<IMediator> _mediator = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<ICurrentUserService> _currentUser = new();

        private SessionsController CreateController()
        {
            var data = new CurrentUserDataDto { UserName = "user.a" };
            _currentUser.SetupGet(u => u.User).Returns(new CurrentUserDto { Data = data });
            _currentUser.SetupGet(u => u.CurrentSessionId).Returns(1001);

            return new SessionsController(_mediator.Object, _mapper.Object, _currentUser.Object);
        }

        private static SessionResponse CreateSession(int id, string userName, bool active, int? app = null) =>
            new()
            {
                Id = id,
                UserName = userName,
                ClientAppInfo = app ?? AppConstants.ApiInsightAppId,
                LogoutTime = active ? null : DateTime.UtcNow.AddHours(-1)
            };

        private void SetupSessions(params SessionResponse[] sessions)
        {
            _mediator
                .Setup(m => m.Send<List<SessionResponse>>(It.IsAny<GetSessionsODataRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sessions.ToList());
        }

        private void SetupTerminate(BaseBooleanResponse response)
        {
            _mediator
                .Setup(m => m.Send<BaseBooleanResponse>(It.IsAny<TerminateSessionRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);
        }

        [Fact]
        public async Task GetActiveSessions_FiltersInactiveAndForeignSessions()
        {
            SetupSessions(
                CreateSession(1, "user.a", active: true),
                CreateSession(2, "user.a", active: false),
                CreateSession(3, "other.user", active: true),
                CreateSession(4, "user.a", active: true, app: 99));

            var result = await CreateController().GetActiveSessions();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var sessions = Assert.IsType<List<SessionResponse>>(ok.Value);
            var session = Assert.Single(sessions);
            Assert.Equal(1, session.Id);
        }

        [Fact]
        public async Task GetAllSessions_ReturnsOwnedApiInsightSessions()
        {
            SetupSessions(
                CreateSession(1, "user.a", active: true),
                CreateSession(2, "other.user", active: true));

            var result = await CreateController().GetAllSessions();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var sessions = Assert.IsType<List<SessionResponse>>(ok.Value);
            Assert.Single(sessions);
        }

        [Fact]
        public async Task GetActiveSessions_RejectsInjectionPayloads()
        {
            await Assert.ThrowsAsync<ValidationException>(
                () => CreateController().GetActiveSessions(filter: "UserName eq 'x'; drop"));
        }

        [Fact]
        public async Task GetSessionById_Found_ReturnsSession()
        {
            SetupSessions(CreateSession(5, "user.a", active: true));

            var result = await CreateController().GetSessionById(5);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(5, ((SessionResponse)ok.Value!).Id);
        }

        [Fact]
        public async Task GetSessionById_NotFound_Throws()
        {
            SetupSessions();

            await Assert.ThrowsAsync<NotFoundException>(() => CreateController().GetSessionById(99));
        }

        [Fact]
        public async Task GetSessionById_ForeignUser_ThrowsValidation()
        {
            SetupSessions(CreateSession(5, "other.user", active: true));

            await Assert.ThrowsAsync<ValidationException>(() => CreateController().GetSessionById(5));
        }

        [Fact]
        public async Task TerminateSession_Success_ReturnsOk()
        {
            SetupSessions(CreateSession(5, "user.a", active: true));
            SetupTerminate(new BaseBooleanResponse { Value = true });

            var result = await CreateController().TerminateSession(5);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.True(((BaseBooleanResponse)ok.Value!).Value);
        }

        [Fact]
        public async Task TerminateSession_SessionNotFound_Throws()
        {
            SetupSessions();

            await Assert.ThrowsAsync<NotFoundException>(() => CreateController().TerminateSession(99));
        }

        [Fact]
        public async Task TerminateSession_NotOwner_Throws()
        {
            SetupSessions(CreateSession(5, "other.user", active: true));

            await Assert.ThrowsAsync<ValidationException>(() => CreateController().TerminateSession(5));
        }

        [Fact]
        public async Task TerminateSession_CurrentSession_Throws()
        {
            SetupSessions(CreateSession(1001, "user.a", active: true));

            await Assert.ThrowsAsync<ValidationException>(() => CreateController().TerminateSession(1001));
        }

        [Fact]
        public async Task TerminateAllCurrentUserSessions_WithTerminableSessions_ReturnsTrueWithoutTerminating()
        {
            SetupSessions(
                CreateSession(1, "user.a", active: true),
                CreateSession(1001, "user.a", active: true));

            var result = await CreateController().TerminateAllCurrentUserSessions();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.True(((BaseBooleanResponse)ok.Value!).Value);
            _mediator.Verify(
                m => m.Send<BaseBooleanResponse>(It.IsAny<TerminateSessionRequest>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task TerminateAllCurrentUserSessions_NothingToTerminate_ReturnsFalse()
        {
            SetupSessions(CreateSession(1001, "user.a", active: true));

            var result = await CreateController().TerminateAllCurrentUserSessions();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.False(((BaseBooleanResponse)ok.Value!).Value);
        }
    }
}
