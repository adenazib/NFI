using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace NFI.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public abstract class ApiController : ControllerBase
    {
        private IMediator _mediator;

        protected IMediator Mediator => _mediator == null ? HttpContext.RequestServices.GetService<IMediator>() : _mediator;
    }
}
