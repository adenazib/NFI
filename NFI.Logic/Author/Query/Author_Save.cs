using Elmah;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NFI.Common.Library.Exceptions;
using NFI.Common.Library.Response;
using NFI.Database;
using NFI.Database.Entity;
using NFI.Logic.Author.Request;
using NFI.Logic.Library;

namespace NFI.Logic.Author.Query.Save
{
    public class Author_Save : Auhtor_Save_Request, IRequest<ResponseBuilder<MAuthor>>
    {
    }

    public class Handler : IRequestHandler<Author_Save, ResponseBuilder<MAuthor>>
    {
        public Handler()
        {
        }

        public async Task<ResponseBuilder<MAuthor>> Handle(Author_Save request, CancellationToken cancellationToken)
        {
            ApplicationDbContext conn = null;
            IDbContextTransaction transaction = null;
            try
            {
                conn = new ApplicationDbContext();
                transaction = conn.Database.BeginTransaction();
                var data = new MAuthor();


                if (string.IsNullOrEmpty(request.AuthorId))
                {
                    data.AuthorId = Guid.NewGuid().ToString();
                    data.Firstname = request.Firstname;
                    data.Lastname = request.Lastname;
                    data.IsActive = request.IsActive == true ? 1 : 0;
                    data.IsDelete = 0;

                    conn.MAuthor.Add(data);
                    conn.SaveChanges();
                }
                else
                {
                    var dtExist = conn.MAuthor.Where(x => x.AuthorId == request.AuthorId).FirstOrDefault();

                    if (dtExist == null)
                    {
                        throw new NotFound_Exception("Data not found");
                    }

                    dtExist.Firstname = request.Firstname;
                    dtExist.Lastname = request.Lastname;
                    dtExist.IsActive = request.IsActive == true ? 1 : 0;
                    conn.MAuthor.Update(dtExist);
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
