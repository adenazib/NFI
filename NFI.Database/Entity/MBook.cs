using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Database.Entity
{
    public class MBook
    {
        [Key]
        public string BookId { get; set; }
        public string AuthorId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string PublicationDate { get; set; }
        public int IsActive { get; set; }
        public int IsDelete { get; set; }
    }
}
