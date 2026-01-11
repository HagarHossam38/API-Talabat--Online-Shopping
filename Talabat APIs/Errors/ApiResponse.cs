namespace Talabat_APIs.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public ApiResponse(int statusCode,string? message=null)//message => optional parameter
        {
            StatusCode = statusCode;
            //if message was null get it by using this (GetDefaultMessageForStatusCode) fn
            Message = message?? GetDefaultMessageForStatusCode(statusCode);
        }
        private string GetDefaultMessageForStatusCode(int statusCode)
        {
            // another synatx for switch case(similar to if condition)
            return statusCode switch
            {
                400=> "A bad request, you have made",
                401=> "You'r Not Authorized",
                404=>"Resource Not Found",
                500=>"Server Error",
                _=> "NULL" // default value
            };
        }
    }
}
