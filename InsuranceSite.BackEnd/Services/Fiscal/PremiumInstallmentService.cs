using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Fiscal.PremiumInstallment;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Fiscal
{
    internal sealed class PremiumInstallmentService : IPremiumInstallmentService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<PremiumInstallmentService> _logger;

        public PremiumInstallmentService(
            IMediator mediator,
            IMapper mapper,
            ILogger<PremiumInstallmentService> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IActionResult> GetPremiumInstallmentsAsync(
            PremiumInstallmentListRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var appRequest = _mapper.Map<PremiumInstallmentListRequest>(request);
                var response = await _mediator.Send<List<PremiumInstallmentResponse>>(appRequest, cancellationToken).ConfigureAwait(false);

                if (response == null)
                {
                    return new BadRequestObjectResult(new { message = "No response from server" });
                }

                var responseDto = _mapper.Map<List<PremiumInstallmentResponseDto>>(response);

                return new OkObjectResult(responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve premium installments");
                return new ObjectResult(new { message = "Failed to retrieve premium installments" })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}

