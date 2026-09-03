using MediatR;
using MapsterMapper;
using Moq;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Services
{
    public class VerificationTokenServiceTests
    {
        private readonly Mock<IMediator> _mediator = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly VerificationTokenService _sut;

        public VerificationTokenServiceTests()
        {
            _sut = new VerificationTokenService(_mediator.Object, _mapper.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<VerificationTokenService>.Instance);
        }

        [Fact]
        public async Task SendVerificationTokenAsync_SendsRequestAndReturnsOk()
        {
            var dto = new VerificationTokenRequestDto { UserName = "user.a", CellPhoneNumber = "09120000000" };
            _mapper.Setup(m => m.Map<VerificationTokenRequest>(dto))
                .Returns(new VerificationTokenRequest { UserName = dto.UserName, CellPhoneNumber = dto.CellPhoneNumber });

            var result = await _sut.SendVerificationTokenAsync(dto, CancellationToken.None);

            var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var body = Assert.IsType<VerificationTokenResponseDto>(ok.Value);
            Assert.True(body.IsSuccess);
            _mediator.Verify(m => m.Send(
                It.Is<VerificationTokenRequest>(r => r.UserName == "user.a" && r.CellPhoneNumber == "09120000000"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SendVerificationTokenAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.SendVerificationTokenAsync(null!, CancellationToken.None));
        }

        [Fact]
        public async Task SendVerificationTokenAsync_MediatorThrows_ReturnsBadRequest()
        {
            var dto = new VerificationTokenRequestDto { UserName = "user.a", CellPhoneNumber = "09120000000" };
            _mapper.Setup(m => m.Map<VerificationTokenRequest>(dto))
                .Returns(new VerificationTokenRequest { UserName = dto.UserName, CellPhoneNumber = dto.CellPhoneNumber });
            _mediator.Setup(m => m.Send(It.IsAny<VerificationTokenRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("upstream down"));

            var result = await _sut.SendVerificationTokenAsync(dto, CancellationToken.None);

            Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ConfirmVerificationTokenAsync_Success_ReturnsOk()
        {
            var dto = new VerificationTokenConfirmationRequestDto { UserName = "user.a", Token = "12345" };
            _mapper.Setup(m => m.Map<VerificationTokenConfirmationRequest>(dto))
                .Returns(new VerificationTokenConfirmationRequest { UserName = dto.UserName, Token = dto.Token });
            _mediator.Setup(m => m.Send<VerificationTokenConfirmationResponse>(It.IsAny<VerificationTokenConfirmationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new VerificationTokenConfirmationResponse { IsSuccess = true, Message = "confirmed" });

            var result = await _sut.ConfirmVerificationTokenAsync(dto, CancellationToken.None);

            var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var body = Assert.IsType<VerificationTokenConfirmationResponseDto>(ok.Value);
            Assert.True(body.IsSuccess);
            Assert.Equal("confirmed", body.Message);
        }

        [Fact]
        public async Task ConfirmVerificationTokenAsync_NotSuccessful_ReturnsBadRequest()
        {
            var dto = new VerificationTokenConfirmationRequestDto { UserName = "user.a", Token = "wrong" };
            _mapper.Setup(m => m.Map<VerificationTokenConfirmationRequest>(dto))
                .Returns(new VerificationTokenConfirmationRequest { UserName = dto.UserName, Token = dto.Token });
            _mediator.Setup(m => m.Send<VerificationTokenConfirmationResponse>(It.IsAny<VerificationTokenConfirmationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new VerificationTokenConfirmationResponse { IsSuccess = false, Message = "mismatch" });

            var result = await _sut.ConfirmVerificationTokenAsync(dto, CancellationToken.None);

            var bad = Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(result);
            Assert.Contains("mismatch", bad.Value!.ToString());
        }

        [Fact]
        public async Task ConfirmVerificationTokenAsync_NullResponse_ReturnsBadRequest()
        {
            var dto = new VerificationTokenConfirmationRequestDto { UserName = "user.a", Token = "12345" };
            _mapper.Setup(m => m.Map<VerificationTokenConfirmationRequest>(dto))
                .Returns(new VerificationTokenConfirmationRequest { UserName = dto.UserName, Token = dto.Token });
            _mediator.Setup(m => m.Send<VerificationTokenConfirmationResponse>(It.IsAny<VerificationTokenConfirmationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((VerificationTokenConfirmationResponse)null!);

            var result = await _sut.ConfirmVerificationTokenAsync(dto, CancellationToken.None);

            Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ConfirmVerificationTokenAsync_MediatorThrows_ReturnsBadRequest()
        {
            var dto = new VerificationTokenConfirmationRequestDto { UserName = "user.a", Token = "12345" };
            _mapper.Setup(m => m.Map<VerificationTokenConfirmationRequest>(dto))
                .Returns(new VerificationTokenConfirmationRequest { UserName = dto.UserName, Token = dto.Token });
            _mediator.Setup(m => m.Send<VerificationTokenConfirmationResponse>(It.IsAny<VerificationTokenConfirmationRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TimeoutException());

            var result = await _sut.ConfirmVerificationTokenAsync(dto, CancellationToken.None);

            Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ConfirmVerificationTokenAsync_NullRequest_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _sut.ConfirmVerificationTokenAsync(null!, CancellationToken.None));
        }
    }
}
