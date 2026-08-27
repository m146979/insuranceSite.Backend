using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken;
using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Services.Captcha;
using InsuranceSite.BackEnd.Versions.v1.Controllers;
using InsuranceSite.BackEnd.Application.Services.Caching;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Antiforgery;
using Moq;
using FluentAssertions;

namespace InsuranceSite.BackEnd.ApiTest
{
    public sealed class VerificationTokenTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<IWebHostEnvironment> _environmentMock;
        private readonly Mock<IAntiforgery> _antiforgeryMock;
        private readonly Mock<IVerificationTokenService> _verificationTokenServiceMock;
        private readonly Mock<ILoginService> _loginServiceMock;
        private readonly Mock<ITokenService> _tokenServiceMock;

        public VerificationTokenTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _cacheServiceMock = new Mock<ICacheService>();
            _configurationMock = new Mock<IConfiguration>();
            _environmentMock = new Mock<IWebHostEnvironment>();
            _antiforgeryMock = new Mock<IAntiforgery>();
            _verificationTokenServiceMock = new Mock<IVerificationTokenService>();
            _loginServiceMock = new Mock<ILoginService>();
            _tokenServiceMock = new Mock<ITokenService>();
        }

        [Fact]
        public async Task VerificationTokenAction_ReturnsOkResult_WhenServiceSucceeds()
        {
            // Arrange
            var requestDto = new VerificationTokenRequestDto
            {
                UserName = "testuser",
                CellPhoneNumber = "09123456789"
            };

            var expectedResponse = new VerificationTokenResponseDto
            {
                IsSuccess = true,
                Message = "Verification token sent"
            };

            _verificationTokenServiceMock
                .Setup(s => s.SendVerificationTokenAsync(It.IsAny<VerificationTokenRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OkObjectResult(expectedResponse));

            using var controller = CreateController();

            // Act
            var result = await controller.SendVerificationToken(requestDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task VerificationTokenAction_ReturnsBadRequest_WhenRequestIsInvalid()
        {
            // Arrange
            var requestDto = new VerificationTokenRequestDto
            {
                UserName = "",
                CellPhoneNumber = ""
            };

            _verificationTokenServiceMock
                .Setup(s => s.SendVerificationTokenAsync(It.IsAny<VerificationTokenRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BadRequestObjectResult(new { message = "Invalid request" }));

            using var controller = CreateController();

            // Act
            var result = await controller.SendVerificationToken(requestDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task VerificationTokenAction_CallsServiceWithCorrectParameters()
        {
            // Arrange
            var requestDto = new VerificationTokenRequestDto
            {
                UserName = "testuser",
                CellPhoneNumber = "09123456789"
            };

            _verificationTokenServiceMock
                .Setup(s => s.SendVerificationTokenAsync(requestDto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OkObjectResult(new { }));

            using var controller = CreateController();

            // Act
            await controller.SendVerificationToken(requestDto, CancellationToken.None);

            // Assert
            _verificationTokenServiceMock.Verify(
                s => s.SendVerificationTokenAsync(requestDto, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task VerificationTokenConfirmationAction_ReturnsOkResult_WhenServiceSucceeds()
        {
            // Arrange
            var requestDto = new VerificationTokenConfirmationRequestDto
            {
                UserName = "testuser",
                Token = "123456"
            };

            var expectedResponse = new VerificationTokenConfirmationResponseDto
            {
                IsSuccess = true,
                Message = "Token confirmed"
            };

            _verificationTokenServiceMock
                .Setup(s => s.ConfirmVerificationTokenAsync(It.IsAny<VerificationTokenConfirmationRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OkObjectResult(expectedResponse));

            using var controller = CreateController();

            // Act
            var result = await controller.ConfirmVerificationToken(requestDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task VerificationTokenConfirmationAction_ReturnsBadRequest_WhenTokenIsEmpty()
        {
            // Arrange
            var requestDto = new VerificationTokenConfirmationRequestDto
            {
                UserName = "testuser",
                Token = ""
            };

            _verificationTokenServiceMock
                .Setup(s => s.ConfirmVerificationTokenAsync(It.IsAny<VerificationTokenConfirmationRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BadRequestObjectResult(new { message = "Token is required" }));

            using var controller = CreateController();

            // Act
            var result = await controller.ConfirmVerificationToken(requestDto, CancellationToken.None);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task VerificationTokenConfirmationAction_CallsServiceWithCorrectParameters()
        {
            // Arrange
            var requestDto = new VerificationTokenConfirmationRequestDto
            {
                UserName = "testuser",
                Token = "123456"
            };

            _verificationTokenServiceMock
                .Setup(s => s.ConfirmVerificationTokenAsync(requestDto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new OkObjectResult(new { }));

            using var controller = CreateController();

            // Act
            await controller.ConfirmVerificationToken(requestDto, CancellationToken.None);

            // Assert
            _verificationTokenServiceMock.Verify(
                s => s.ConfirmVerificationTokenAsync(requestDto, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task VerificationTokenRequestDto_HasRequiredProperties()
        {
            // Arrange
            var dto = new VerificationTokenRequestDto
            {
                UserName = "user1",
                CellPhoneNumber = "09123456789"
            };

            // Assert
            dto.UserName.Should().Be("user1");
            dto.CellPhoneNumber.Should().Be("09123456789");
        }

        [Fact]
        public async Task VerificationTokenConfirmationRequestDto_HasRequiredProperties()
        {
            // Arrange
            var dto = new VerificationTokenConfirmationRequestDto
            {
                UserName = "user1",
                Token = "123456"
            };

            // Assert
            dto.UserName.Should().Be("user1");
            dto.Token.Should().Be("123456");
        }

        private AuthenticationController CreateController()
        {
            var controller = new AuthenticationController(
                _loginServiceMock.Object,
                _tokenServiceMock.Object,
                _mapperMock.Object,
                _mediatorMock.Object,
                _cacheServiceMock.Object,
                _configurationMock.Object,
                _environmentMock.Object,
                _antiforgeryMock.Object,
                _verificationTokenServiceMock.Object,
                new CaptchaChallengeStore());

            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            return controller;
        }
    }
}
