using Microsoft.AspNetCore.Mvc;
using NFI.Common.Library.Response;
using NFI.Database.Entity;
using NFI.Logic.Author.Query;
using NFI.Logic.Author.Query.Delete;
using NFI.Logic.Author.Query.Get;
using NFI.Logic.Author.Query.Save;
using NFI.Logic.Library;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NFI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ApiController
    {
        public AuthorController() { }
        [HttpGet("get")]
        public async Task<ActionResult<ResponseBuilder<MAuthor>>> Author_Get([FromQuery] Author_Get request)
        {
            return await Mediator.Send(request);
        }

        [HttpGet("get-list")]
        public async Task<ActionResult<ResponseBuilder<List<MAuthor>>>> Author_GetList([FromQuery] Author_GetList request)
        {
            return await Mediator.Send(request);
        }

        [HttpPost("save")]
        public async Task<ActionResult<ResponseBuilder<MAuthor>>> Author_Save([FromBody] Author_Save request)
        {
            if (ModelState.IsValid)
            {
                return await Mediator.Send(request);
            }
            else
            {
                throw new Exception("");
            }
        }

        [HttpDelete("delete")]
        public async Task<ActionResult<ResponseBuilder<MAuthor>>> Author_Delete([FromQuery] Author_Delete request)
        {
            return await Mediator.Send(request);
        }
    }
}
