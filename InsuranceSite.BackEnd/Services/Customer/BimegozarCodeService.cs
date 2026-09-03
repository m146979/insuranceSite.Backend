using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BimegozarCodes;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    public interface IBimegozarCodeService
    {
        Task<IActionResult> GetMyBimegozarCodesAsync(MyBimegozarCodesRequestDto request, CancellationToken cancellationToken);
    }

    internal class BimegozarCodeService : IBimegozarCodeService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<BimegozarCodeService> _logger;

        public BimegozarCodeService(
            IMediator mediator,
            IMapper mapper,
            ILogger<BimegozarCodeService> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IActionResult> GetMyBimegozarCodesAsync(
            MyBimegozarCodesRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var appRequest = new MyBimegozarCodesRequest
                {
                    PartyInquiry = _mapper.Map<PartyInquiryByUniqueIdentifierRequest>(request)
                };

                var response = await _mediator.Send<MyBimegozarCodesResponse>(appRequest, cancellationToken).ConfigureAwait(false);

                if (response == null)
                    return new BadRequestObjectResult(new { message = "No response from server" });

                var responseDto = _mapper.Map<MyBimegozarCodesResponseDto>(response);

                _logger.LogInformation(
                    "Retrieved {Count} bimegozar codes for national code {NationalCode}",
                    responseDto.BimegozarCodes.Count, request.NationalCode);

                return new OkObjectResult(responseDto);
            }
            catch (Exception ex)
            {
                ArgumentNullException.ThrowIfNull(request);
                _logger.LogError(ex, "Failed to retrieve bimegozar codes for national code {NationalCode}", request.NationalCode);
                return new BadRequestObjectResult(new { message = ex.Message });
            }
        }
    }
}

