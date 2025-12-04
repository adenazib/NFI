using Elmah;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Author.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Author.Query.Delete
{
    public class Author_Delete : Auhtor_Delete_Request, IRequest<ResponseBuilder<MAuthor>>
    {
    }

    public class Handler : IRequestHandler<Author_Delete, ResponseBuilder<MAuthor>>
    {
        public Handler() { }

        public async Task<ResponseBuilder<MAuthor>> Handle(Author_Delete request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            IDbContextTransaction transaction = null;
            try
            {
                conn = new ApplicationDbContext();
                transaction = conn.Database.BeginTransaction();
                var data = new MAuthor();

                var dtExist = conn.MAuthor.Where(x => x.AuthorId == request.AuthorId).FirstOrDefault();

                if (dtExist == null)
                {
                    throw new NotFound_Exception("Data not found");
                }

                dtExist.IsActive = 0;
                dtExist.IsDelete =  1;
                conn.MAuthor.Update(dtExist);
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
