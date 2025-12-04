using System.Net;
using System.Text.Json.Serialization;

namespace RG2025_BPA.Common.Library.Response
{
    public class HttpCommon_Response
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonIgnore]
        private int Code { get; set; }
        public int NCode
        {
            get
            {
                if (IsSuccess)
                {
                    return (int)HttpStatusCode.OK;
                }
                else
                {
                    return Code;
                }
            }
            set => Code = value;
        }
    }
}
