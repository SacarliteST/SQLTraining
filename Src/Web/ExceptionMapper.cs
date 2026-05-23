using Microsoft.AspNetCore.Http;
using SqlTraining.Application.Common.Exceptions;

namespace SqlTraining.Web;

internal static class ExceptionMapper
{
    public static int MapToStatusCode(this Exception exception)
    {
        switch (exception)
        {
            case ArgumentException:
                return StatusCodes.Status400BadRequest;
            case EntityNotFoundException:
                return StatusCodes.Status404NotFound;
            default:
                return StatusCodes.Status500InternalServerError;
        }
    }
}
