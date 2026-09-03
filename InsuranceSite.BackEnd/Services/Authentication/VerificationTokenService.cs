using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal sealed class VerificationTokenService : IVerificationTokenService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<VerificationTokenService> _logger;

        public VerificationTokenService(
            IMediator mediator,
            IMapper mapper,
            ILogger<VerificationTokenService> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        public Task<IActionResult> SendVerificationTokenAsync(
            VerificationTokenRequestDto request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return SendVerificationTokenCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> SendVerificationTokenCoreAsync(
            VerificationTokenRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var appRequest = _mapper.Map<VerificationTokenRequest>(request);
                await _mediator.Send(appRequest, cancellationToken).ConfigureAwait(false);

                _logger.LogInformation("Verification token sent to user {Username}", request.UserName);

                return new OkObjectResult(new VerificationTokenResponseDto
                {
                    IsSuccess = true,
                    Message = "Verification token sent successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification token to user {Username}", request.UserName);
                return new BadRequestObjectResult(new { message = "ارسال توکن تأیید ناموفق بود" });
            }
        }

        public Task<IActionResult> ConfirmVerificationTokenAsync(
            VerificationTokenConfirmationRequestDto request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ConfirmVerificationTokenCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> ConfirmVerificationTokenCoreAsync(
            VerificationTokenConfirmationRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var appRequest = _mapper.Map<VerificationTokenConfirmationRequest>(request);
                var response = await _mediator.Send<VerificationTokenConfirmationResponse>(appRequest, cancellationToken).ConfigureAwait(false);

                if (response == null || !response.IsSuccess)
                {
                    return new BadRequestObjectResult(new { message = response?.Message ?? "Token confirmation failed" });
                }

                _logger.LogInformation("Verification token confirmed for user {Username}", request.UserName);

                return new OkObjectResult(new VerificationTokenConfirmationResponseDto
                {
                    IsSuccess = true,
                    Message = response.Message ?? "Token confirmed successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to confirm verification token for user {Username}", request.UserName);
                return new BadRequestObjectResult(new { message = "تأیید توکن ناموفق بود" });
            }
        }
    }
}

