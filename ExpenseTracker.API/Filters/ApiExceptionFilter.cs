using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.API.Filters;

// Central place to translate the exceptions application services throw (KeyNotFoundException
// for "that id doesn't exist", ValidationException/ArgumentException for "that input is
// invalid") into the right HTTP status code, so individual controller actions don't each need
// their own try/catch.
public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var (statusCode, message) = context.Exception switch
        {
            KeyNotFoundException ex => (StatusCodes.Status404NotFound, ex.Message),
            ValidationException ex => (StatusCodes.Status400BadRequest, ex.Message),
            ArgumentException ex => (StatusCodes.Status400BadRequest, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(context.Exception, "Unhandled exception handling {Path}", context.HttpContext.Request.Path);
        }

        context.Result = new ObjectResult(message) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }
}
