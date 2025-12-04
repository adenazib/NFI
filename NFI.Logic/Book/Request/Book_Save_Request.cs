using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Logic.Book.Request
{
    public class Book_Save_Request
    {
        public string? BookId { get; set; }
        public string AuthorId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string PublicationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
