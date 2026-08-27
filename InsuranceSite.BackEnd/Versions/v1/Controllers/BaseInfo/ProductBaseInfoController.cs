using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.Product;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.Prodcuts;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Product;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.BaseInfo
{
    [Route("api/v{version:apiVersion}/product/base-info")]
    [EitAuthorize]
    internal class ProductBaseInfoController : EitBaseController
    {
        public ProductBaseInfoController(IMediator mediator, IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        [Route("products")]
        public async Task<IActionResult> GetProductsBaseInfo(CancellationToken cancellationToken)
        {
            var query = new ProductsBaseInfoRequest();
            var response = await _mediator.Send<List<ProductsBaseInfoResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<ProductsBaseInfoResponseDto>>(response);
            return Ok(responseDto);
        }
    }
}
