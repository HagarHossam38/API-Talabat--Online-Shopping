namespace Talabat_APIs.Errors
{
    //Class that will represent Server Error
    public class ApiExceptionResponse : ApiResponse
    {
        public string Details { get; set; }
        public ApiExceptionResponse(int statusCode, string? message = null, string? details = null) 
            : base(statusCode, message)
        {
            //Message And details=> Optional param
            Details = details;
        }
    }
}
