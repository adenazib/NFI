using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RG2025_BPA.Common.Library.Response
{
    public class PaginGlobalResponse<TEntity>
    {
        public int start { get; set; }
        public int row { get; set; }
        public int page { get; set; }
        public string search { get; set; }
        public string order_by { get; set; }
        public string ascending { get; set; }
        public int count { get; set; }
        public int pageAll { get; set; }
        public TEntity Data { get; set; }
    }
}
