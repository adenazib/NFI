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

namespace NFI.Logic.Book.Query.Save
{
    public class Book_Save : Book_Save_Request, IRequest<ResponseBuilder<MBook>>
    {
    }

    public class Handler : IRequestHandler<Book_Save, ResponseBuilder<MBook>>
    {
        public Handler() { 
            
        }

        public async Task<ResponseBuilder<MBook>> Handle(Book_Save request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            IDbContextTransaction transaction = null;
            try
            {
                conn = new ApplicationDbContext();
                transaction = conn.Database.BeginTransaction();
                var data = new MBook();


                if (string.IsNullOrEmpty(request.BookId))
                {
                    data.BookId = Guid.NewGuid().ToString();
                    data.AuthorId = request.AuthorId;
                    data.Genre = request.Genre;
                    data.PublicationDate = request.PublicationDate;
                    data.Title = request.Title;
                    data.IsActive = request.IsActive == true ? 1 : 0;
                    data.IsDelete = 0;

                    conn.MBook.Add(data);
                    conn.SaveChanges();
                }
                else
                {
                    var dtExist = conn.MBook.Where(x => x.BookId == request.BookId).FirstOrDefault();

                    if (dtExist == null)
                    {
                        throw new NotFound_Exception("Data not found");
                    }

                    dtExist.PublicationDate = request.PublicationDate;
                    dtExist.Title = request.Title;
                    dtExist.Genre = request.Genre;
                    dtExist.AuthorId = request.AuthorId;
                    dtExist.IsActive = request.IsActive == true ? 1 : 0;
                    conn.MBook.Update(dtExist);
                    conn.SaveChanges();
                }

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
