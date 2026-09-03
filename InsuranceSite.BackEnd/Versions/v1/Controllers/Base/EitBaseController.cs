using Asp.Versioning;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Base
{
    [ApiController]
    [ApiVersion("1.0")]
    public class EitBaseController : Controller
    {
        protected IMediator _mediator { get; }
        protected IMapper _mapper { get; }

        public EitBaseController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }
    }
}
