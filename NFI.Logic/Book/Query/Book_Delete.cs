using Elmah;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Book.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Book.Query.Delete
{
    public class Book_Delete : Book_Delete_Request, IRequest<ResponseBuilder<MBook>>
    {
    }

    public class Handler : IRequestHandler<Book_Delete, ResponseBuilder<MBook>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<MBook>> Handle(Book_Delete request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            IDbContextTransaction transaction = null;
            try
            {
                conn = new ApplicationDbContext();
                transaction = conn.Database.BeginTransaction();
                var data = new MBook();

                var dtExist = conn.MBook.Where(x => x.BookId == request.BookId).FirstOrDefault();

                if (dtExist == null)
                {
                    throw new NotFound_Exception("Data not found");
                }

                dtExist.IsActive = 0;
                dtExist.IsDelete =  1;
                conn.MBook.Update(dtExist);
                conn.SaveChanges();

                transaction.Commit();
                return data.Response();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw ex;
            }
            finally
            {
                if (conn != null) { conn.Dispose(); }
            }
        }
    }
}
