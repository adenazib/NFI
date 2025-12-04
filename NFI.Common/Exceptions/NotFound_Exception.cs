using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Common.Library.Exceptions
{
    public class NotFound_Exception : FileNotFoundException
    {
        public IEnumerable<string> ErrorsMessage { get; set; } = new List<string>();
        public NotFound_Exception(IEnumerable<string> errorsMessage) : base()
        {
            ErrorsMessage = errorsMessage;
        }

        public NotFound_Exception() : base()
        {
            ErrorsMessage = new List<string> { "Data Not Found" };
        }
        public NotFound_Exception(string message)
        {
            ErrorsMessage = new List<string> { message };
        }

    }
}
