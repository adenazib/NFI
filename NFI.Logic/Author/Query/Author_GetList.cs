using Elmah;
using MediatR;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Author.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Author.Query
{
    public class Author_GetList : Auhtor_GetList_Request, IRequest<ResponseBuilder<List<MAuthor>>>
    {
    }

    public class Handler : IRequestHandler<Author_GetList, ResponseBuilder<List<MAuthor>>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<List<MAuthor>>> Handle(Author_GetList request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            try
            {
                conn = new ApplicationDbContext();
                var data = new List<MAuthor>();

                data = (from a in conn.MAuthor
                        where a.IsDelete == 0
                        select a).ToList();

                if (data.Count == 0)
                {
                    throw new NotFound_Exception("Data not found!");
                }

                return data.Response();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (conn != null) { conn.Dispose(); }
            }
        }
    }
}
