using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Text.Json;
using Talabat_APIs.Errors;

namespace Talabat_APIs.Middlewares
{
    public class ExceptionMiddleware
    {
        public RequestDelegate _next { get; }
        public ILogger<ExceptionMiddleware> _logger { get; }
        public IHostEnvironment _env { get; }
        public ExceptionMiddleware(RequestDelegate next,
            ILogger<ExceptionMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next; // move request from middleware to another
            _logger = logger; //log errors
            _env=env;
        }

   

        //Middleware class must has InvokeAsync Method
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
               await _next.Invoke(context);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, ex.Message); //log error in console
                //if we in production environment we need to (log error in database "Save it")

                //Response Header
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;


                //Repsonse Body
                // we can choose one of the created errors classes (Api Response/ApiValidationErrorResponse)
                //Or Create new error class that will represent Server Error

                //1. Create ApiExceptionResponse class that reprsent error body

                //2. Check environment=> depend on the environment (Development/production) response will differ
                // Development environment=> Show all details about error
                // unlike production environment=> show status code

                //3. create object from ApiExceptionResponse
                //if  environment is Development return  ApiExceptionResponse object with all details
                //else return  ApiExceptionResponse object with status code only
                var response =_env.IsDevelopment()? //if  environment is Development
                    new ApiExceptionResponse(500,ex.Message,ex.StackTrace.ToString())
                    ://else
                    new ApiExceptionResponse(500);

                //ex.StackTrace.ToString() retuen deatils of errors 

                //The returned Response must be in json format
                //so we need to convert "response" var to json format
                var resultjson=JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(resultjson); //Write Async to show repsonse body

            }
        }
    }
}
