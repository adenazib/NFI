using Microsoft.AspNetCore.Mvc.Filters;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NFI.Common.Library.Response;
using NFI.Common.Library.Exceptions;
using Serilog;
using Elmah;

namespace NFI.API._
{
    public class ExceptionFilter : ExceptionFilterAttribute
    {
        private static IWebHostEnvironment _env;
        private static IHttpContextAccessor _httpContextAccessor;
        public static void Configure(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }
        public static HttpContext Current => _httpContextAccessor.HttpContext;
        public override void OnException(ExceptionContext context)
        {
            //ErrorSignal.FromCurrentContext().Raise(context.Exception);
            var data = _httpContextAccessor.HttpContext;
            var type = context.Exception.GetType();
            // ValidationException fluent valiadtion
            if (type == typeof(ValidationException))
            {
                var exception = context.Exception as ValidationException;

                var validationError = new ResponseBuilder<List<string>>
                {
                    Error = new Common.Library.Response.Error
                    {
                        IsError = true,
                        //ErrorId = _log.ErrorId(),
                        ErrorType = "VALIDATION",
                        ErrorMessages = exception.Errors.Select(s => s.ErrorMessage).ToList()
                    }
                };

                context.Result = new BadRequestObjectResult(validationError);

                context.ExceptionHandled = true;
                return;
            }

            // UnauthorizedAccessException
            if (type == typeof(UnauthorizedAccessException))
            {
                var exception = context.Exception as UnauthorizedAccessException;

                var unauthorizedAccessException = new ResponseBuilder<List<string>>
                {
                    Error = new Common.Library.Response.Error
                    {
                        IsError = true,
                        //ErrorId = _log.ErrorId(),
                        ErrorType = "UNAUTHORIZE_ACCESS",
                        ErrorMessages = new List<string> { exception.Message },
                    }
                };

                if (_env.EnvironmentName.ToLower().Contains("dev"))
                {
                    unauthorizedAccessException.Error.ErrorMessages.Add(context.Exception.StackTrace);
                }


                context.Result = new UnauthorizedObjectResult(unauthorizedAccessException);

                context.ExceptionHandled = true;
                return;
            }

            if (type == typeof(Unauthenticated_Exception))
            {
                var exception = context.Exception as Unauthenticated_Exception;

                var unauthorizedAccessException = new ResponseBuilder<List<string>>
                {
                    Error = new Common.Library.Response.Error
                    {
                        IsError = true,
                        //ErrorId = _log.ErrorId(),
                        ErrorType = "UNAUTHORIZE_ACCESS",
                        ErrorMessages = new List<string> { exception.Message },
                    }
                };

                if (_env.EnvironmentName.ToLower().Contains("dev"))
                {
                    unauthorizedAccessException.Error.ErrorMessages.Add(context.Exception.StackTrace);
                }


                context.Result = new UnauthorizedObjectResult(unauthorizedAccessException);

                context.ExceptionHandled = true;
                return;
            }


            if (type == typeof(BadRequest_Exception))
            {
                var exception = context.Exception as BadRequest_Exception;

                var badreq = new ResponseBuilder<List<string>>
                {
                    Error = new Common.Library.Response.Error
                    {
                        IsError = true,
                        //ErrorId = _log.ErrorId(),
                        ErrorType = "BAD_REQUEST",
                        ErrorMessages = exception.ErrorsMessage.ToList()
                    }
                };


                context.Result = new ObjectResult(badreq)
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
                context.ExceptionHandled = true;
                return;
            }

            // untuk error yang belum di handle
            var unknownError = new ResponseBuilder<List<string>>
            {
                Error = new Common.Library.Response.Error
                {
                    IsError = true,
                    ErrorId = Guid.NewGuid().ToString(),
                    ErrorType = "UNKNOWN",
                    ErrorMessages = new List<string> { "Internal Server Error" }
                }
            };

            if (_env.EnvironmentName.ToLower().Contains("dev"))
            {
                Log.Logger = new LoggerConfiguration()
                        .Filter.ByExcluding(logEvent =>
        logEvent.Properties.TryGetValue("SourceContext", out var sourceContext) &&
        sourceContext.ToString().Contains("System.Net.Http.HttpClient") &&
        logEvent.Level == Serilog.Events.LogEventLevel.Information)
                        .WriteTo.Console()
                        .WriteTo.File("logs/nfiapi.txt", rollingInterval: RollingInterval.Day)
                        .CreateLogger();

                unknownError.Error.ErrorMessages.Add(context.Exception.Message);

                Log.Error(context.Exception.Message);


                if (context.Exception.InnerException != null)
                {
                    unknownError.Error.ErrorMessages.Add("InnerException ==> ");
                    unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.Message);
                    unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.StackTrace);
                    Log.Error(context.Exception.InnerException.Message);

                    if (context.Exception.InnerException.InnerException != null)
                    {
                        unknownError.Error.ErrorMessages.Add("InnerException ==> ");
                        unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.InnerException.Message);
                        unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.InnerException.StackTrace);
                        Log.Error(context.Exception.InnerException.InnerException.Message);
                        Log.Error(context.Exception.InnerException.InnerException.StackTrace);

                        if (context.Exception.InnerException.InnerException.InnerException != null)
                        {
                            unknownError.Error.ErrorMessages.Add("InnerException ==> ");
                            unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.InnerException.InnerException.Message);
                            unknownError.Error.ErrorMessages.Add(context.Exception.InnerException.InnerException.InnerException.StackTrace);
                            Log.Error(context.Exception.InnerException.InnerException.InnerException.Message);
                            Log.Error(context.Exception.InnerException.InnerException.InnerException.StackTrace);


                        }
                    }

                }


                unknownError.Error.ErrorMessages.Add(context.Exception.StackTrace);
                Log.Error(context.Exception.StackTrace);


            }
            else
            {

                Log.Error(context.Exception.Message);
                if (context.Exception.Message.Contains("inner exception"))
                {
                    Log.Error(context.Exception.InnerException.Message);
                }
                Log.Error(context.Exception.StackTrace);
            }


            context.Result = new ObjectResult(unknownError)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };

            context.ExceptionHandled = true;
            SentrySdk.CaptureException(context.Exception);
        }

    }

}
