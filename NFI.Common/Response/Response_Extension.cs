using NFI.Common.Library.Response;

namespace NFI.Logic.Library
{
    public static class Response_Extension
    {

        public static ResponseBuilder<T> ResponseCreate<T>(this T response, bool isPlural = false)
        {

            return new ResponseBuilder<T>
            {
                //Message = isPlural ? ResponseLang.Response_CreatePlural : ResponseLang.Response_Create,
                Data = response,
            };
        }

        public static ResponseBuilder<T> ResponseRemove<T>(this T response)
        {

            return new ResponseBuilder<T>
            {
                //Message = ResponseLang.Response_Delete,
                Data = response,
            };
        }

        public static ResponseBuilder<T> ResponseChange<T>(this T response)
        {

            return new ResponseBuilder<T>
            {
                //Message = ResponseLang.Response_Update,
                Data = response,
            };
        }

        public static ResponseBuilder<T> ResponseRead<T>(this T response)
        {
            return new ResponseBuilder<T>
            {
                Data = response,
            };
        }
        public static ResponseBuilder<T> ResponseRead<T>(this T response, string message)
        {
            return new ResponseBuilder<T>
            {
                Message = message,
                Data = response,
            };
        }


        public static ResponseBuilder<T> Response<T>(this T response)
        {
            return new ResponseBuilder<T>
            {
                Data = response,
            };
        }

        //public static ResponseBuilder<T> Response<T>(this T response, string message)
        //{
        //    return new ResponseBuilder<T>
        //    {
        //        Message = message,
        //        Data = response,
        //    };
        //}


    }
}
