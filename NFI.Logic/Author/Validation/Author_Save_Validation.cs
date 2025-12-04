using FluentValidation;
using NFI.Logic.Author.Query.Get;
using NFI.Logic.Author.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Logic.Author.Validation
{
    public class Author_Save_Validation : AbstractValidator<Auhtor_Save_Request>
    {
        public Author_Save_Validation()
        {
            RuleFor(x => x.Firstname).NotEmpty();
            RuleFor(x => x.Lastname).NotEmpty();
            RuleFor(x => x.IsActive).NotEmpty();
        }
    }
}
