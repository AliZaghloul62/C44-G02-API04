using Domain.Exceptions;
using Shared.ErrorModels;
using System.Net;

namespace E_Commerce.MiddleWares
{
    public class GlobalExceptionHandlingMiddleWar
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleWar> _logger;

        public GlobalExceptionHandlingMiddleWar(RequestDelegate next,ILogger<GlobalExceptionHandlingMiddleWar> logger) 
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext) 
        {
            try 
            {
                await _next(httpContext);
                if (httpContext.Response.StatusCode == (int)HttpStatusCode.NotFound)
                    await HandelNotFoundEndPointException(httpContext);

            }
            catch (Exception ex) 
            {
                _logger.LogError($"someThing Went Wrong{ex}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandelNotFoundEndPointException(HttpContext httpContext)
        {
           httpContext.Response.ContentType="application/json";
            var response = new ErrorDetails
            {
                StatusCode=(int) HttpStatusCode.NotFound,
                ErrorMessage=$"The EndPoint{httpContext.Request.Path} NotFound"

            }.ToString();
            await httpContext.Response.WriteAsync(response);    
        }

        //Handle Exceotions
        public async Task HandleExceptionAsync(HttpContext httpContext,Exception exception)
        {
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            //set content Type "Application/json"
            httpContext.Response.ContentType="application/json";
            httpContext.Response.StatusCode = exception switch 
            {
                NotFoundException=>(int) HttpStatusCode.NotFound,
               _ =>(int)HttpStatusCode.InternalServerError
            };
            //return standered response
            var Response = new ErrorDetails
            {
                StatusCode = httpContext.Response.StatusCode,
                ErrorMessage = exception.Message

            }.ToString();

            await httpContext.Response.WriteAsync(Response);

        }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    }
}
