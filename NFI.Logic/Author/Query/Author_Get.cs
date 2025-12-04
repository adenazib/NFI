using Elmah;
using MediatR;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Author.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Author.Query.Get
{
    public class Author_Get : Auhtor_Get_Request, IRequest<ResponseBuilder<MAuthor>>
    {
    }

    public class Handler : IRequestHandler<Author_Get, ResponseBuilder<MAuthor>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<MAuthor>> Handle(Author_Get request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            try
            {
                conn = new ApplicationDbContext();
                var data = new MAuthor();

                data = (from a in conn.MAuthor
                        where a.IsDelete == 0
                        select a).FirstOrDefault();

                if (data == null)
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
