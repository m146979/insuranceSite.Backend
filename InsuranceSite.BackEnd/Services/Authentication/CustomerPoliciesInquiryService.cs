using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.CustomerPoliciesInquiry;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal sealed class CustomerPoliciesInquiryService : ICustomerPoliciesInquiryService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerPoliciesInquiryService> _logger;

        public CustomerPoliciesInquiryService(
            IMediator mediator,
            IMapper mapper,
            ILogger<CustomerPoliciesInquiryService> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IActionResult> GetCustomerPoliciesAsync(
            CustomerPoliciesInquiryRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var appRequest = _mapper.Map<CustomerPoliciesInquiryRequest>(request);
                var response = await _mediator.Send<CustomerPoliciesInquiryResponse>(appRequest, cancellationToken).ConfigureAwait(false);

                if (response == null)
                {
                    ArgumentNullException.ThrowIfNull(request);
                    return new BadRequestObjectResult(new { message = "No response from server" });
                }

                var responseDto = _mapper.Map<CustomerPoliciesInquiryResponseDto>(response);

                _logger.LogInformation("Customer policies retrieved for CustomerId: {CustomerId}", request.CustomerId);

                return new OkObjectResult(responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve customer policies for CustomerId: {CustomerId}", request.CustomerId);
                return new BadRequestObjectResult(new { message = ex.Message });
            }
        }
    }
}

