using ECommerce.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Data);
            }
            else
            {
                return ToProblem(result.Errors);
            }
           
        }
        public static ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess)
            {
                return new OkResult();
            }
            else
            {
                return ToProblem(result.Errors);
            }

        }
        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors.First();
            var statusCode = firstError.ErrorType switch
            {
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
              ErrorType.NotFound => StatusCodes.Status404NotFound,
              ErrorType.Conflict => StatusCodes.Status409Conflict,
              ErrorType.UnAuthorized => StatusCodes.Status401Unauthorized,
              ErrorType.Forbidden => StatusCodes.Status403Forbidden,
              ErrorType.InvalidCredintails => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError

            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.Code,
                Detail = firstError.Description,
                Extensions = { ["errors"] = errors }
            };
            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };

        }
        protected string GetEmailFromToken()
        {
             return User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("No Email Claim Found");
        }
    }
}

