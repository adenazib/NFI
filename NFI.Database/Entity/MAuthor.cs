using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Database.Entity
{
    public class MAuthor
    {
        [Key]
        public string AuthorId { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Firstname { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Lastname { get; set; }
        public int IsActive { get; set; }
        public int IsDelete { get; set; }
    }
}
