using Elmah;
using MediatR;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Book.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Book.Query
{
    public class Book_GetList : Book_GetList_Request, IRequest<ResponseBuilder<List<MBook>>>
    {
    }

    public class Handler : IRequestHandler<Book_GetList, ResponseBuilder<List<MBook>>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<List<MBook>>> Handle(Book_GetList request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            try
            {
                conn = new ApplicationDbContext();
                var data = new List<MBook>();

                data = (from a in conn.MBook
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
