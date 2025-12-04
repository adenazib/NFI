using Elmah;
using MediatR;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Book.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Book.Query.Get
{
    public class Book_Get : Book_Get_Request, IRequest<ResponseBuilder<MBook>>
    {
    }

    public class Handler : IRequestHandler<Book_Get, ResponseBuilder<MBook>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<MBook>> Handle(Book_Get request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            try
            {
                conn = new ApplicationDbContext();
                var data = new MBook();

                data = (from a in conn.MBook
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
