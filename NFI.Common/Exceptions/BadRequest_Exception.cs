using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NFI.Common.Library.Exceptions
{
    public class BadRequest_Exception : Exception
    {
        public IEnumerable<string> ErrorsMessage { get; set; } = new List<string>();
        public BadRequest_Exception(IEnumerable<string> errorsMessage) : base()
        {
            ErrorsMessage = errorsMessage;
        }

        public BadRequest_Exception(string message) : base()
        {
            ErrorsMessage = new List<string> { message };
        }

    }
}
