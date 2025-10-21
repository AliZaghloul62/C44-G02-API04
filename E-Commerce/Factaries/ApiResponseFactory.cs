using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;
using System.Net;

namespace E_Commerce.Factaries
{
    public class ApiResponseFactory
    {
        public static IActionResult CustomValidationErrors(ActionContext actionContext) 
        {
            //Get all errors in modelstate
            var errors = actionContext.ModelState.Where(e => e.Value.Errors.Any())
                .Select(e => new ValidationError 
                {
                    FiledId = e.Key,
                    Errors=e.Value.Errors.Select(e=>e.ErrorMessage)    
                });
            //create custom Response
            var response = new ValidationErrorResponse
            {
                StatusCode=(int)HttpStatusCode.BadRequest,
                ErrorMessage="there Is A Problem With Validation",
                Errors=errors
            };

            return new BadRequestObjectResult(response);

        }

    }
}