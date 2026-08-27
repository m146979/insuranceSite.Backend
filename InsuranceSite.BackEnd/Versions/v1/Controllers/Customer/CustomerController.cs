using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.CustomerPoliciesInquiry;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Customer
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    public class CustomerController : EitBaseController
    {
        private readonly ICustomerPoliciesInquiryService _customerPoliciesInquiryService;
        private readonly IBimegozarCodeService _bimegozarCodeService;

        public CustomerController(
            ICustomerPoliciesInquiryService customerPoliciesInquiryService,
            IBimegozarCodeService bimegozarCodeService,
            IMediator mediator,
            IMapper mapper) : base(mediator, mapper)
        {
            _customerPoliciesInquiryService = customerPoliciesInquiryService;
            _bimegozarCodeService = bimegozarCodeService;
        }

        /// <summary>
        /// کدهای بیمه‌گذار (BimegozarCodeSelector) — resolves the logged-in person's
        /// own customer code(s) from BimeApi via national code + birth date.
        /// </summary>
        [HttpGet("my-bimegozar-codes")]
        [ProducesResponseType(typeof(MyBimegozarCodesResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyBimegozarCodes(
            [FromQuery] MyBimegozarCodesRequestDto request,
            CancellationToken cancellationToken)
        {
            return await _bimegozarCodeService.GetMyBimegozarCodesAsync(request, cancellationToken).ConfigureAwait(false);
        }

        [HttpGet("policies/inquiry")]
        [ProducesResponseType(typeof(CustomerPoliciesInquiryResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCustomerPolicies(
            [FromQuery] CustomerPoliciesInquiryRequestDto request,
            CancellationToken cancellationToken)
        {
            return await _customerPoliciesInquiryService.GetCustomerPoliciesAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}

