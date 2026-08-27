using Asp.Versioning;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Base
{
    [ApiController]
    [ApiVersion("1.0")]
    public class EitBaseController(IMediator mediator, IMapper mapper) : Controller
    {
        protected IMediator _mediator { get; } = mediator;
        protected IMapper _mapper { get; } = mapper;
    }
}
