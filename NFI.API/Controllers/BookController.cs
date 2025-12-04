using Microsoft.AspNetCore.Mvc;
using NFI.Common.Library.Response;
using NFI.Database.Entity;
using NFI.Logic.Book.Query;
using NFI.Logic.Book.Query.Delete;
using NFI.Logic.Book.Query.Get;
using NFI.Logic.Book.Query.Save;
using NFI.Logic.Library;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NFI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ApiController
    {
        public BookController() { }
        [HttpGet("get")]
        public async Task<ActionResult<ResponseBuilder<MBook>>> Book_Get([FromQuery] Book_Get request)
        {
            return await Mediator.Send(request);
        }

        [HttpGet("get-list")]
        public async Task<ActionResult<ResponseBuilder<List<MBook>>>> Book_GetList([FromQuery] Book_GetList request)
        {
            return await Mediator.Send(request);
        }

        [HttpPost("save")]
        public async Task<ActionResult<ResponseBuilder<MBook>>> Book_Save([FromBody] Book_Save request)
        {
            return await Mediator.Send(request);
        }

        [HttpDelete("delete")]
        public async Task<ActionResult<ResponseBuilder<MBook>>> Book_Delete([FromQuery] Book_Delete request)
        {
            return await Mediator.Send(request);
        }
    }
}
