using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Fiscal.PremiumInstallment;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Fiscal
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    public class PremiumInstallmentController : EitBaseController
    {
        private readonly IPremiumInstallmentService _premiumInstallmentService;

        public PremiumInstallmentController(
            IPremiumInstallmentService premiumInstallmentService,
            IMediator mediator,
            IMapper mapper) : base(mediator, mapper)
        {
            _premiumInstallmentService = premiumInstallmentService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PremiumInstallmentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPremiumInstallmentList(
            [FromQuery] PremiumInstallmentListRequestDto request,
            CancellationToken cancellationToken)
        {
            return await _premiumInstallmentService.GetPremiumInstallmentsAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}

