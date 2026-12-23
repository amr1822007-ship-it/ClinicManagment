using Microsoft.AspNetCore.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace ClinicManagment.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppExceptions app ?
                Results.Problem(statusCode: app.StatusCode , detail: app.Message , instance: httpContext.Request.Path) 
              : Results.Problem(statusCode: 500 , detail: "An internal error occurred.", 
                instance: httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            return  true;
        }
    }
}
