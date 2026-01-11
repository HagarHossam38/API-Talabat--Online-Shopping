namespace Talabat_APIs.Errors
{
    public class ApiValidationErrorResponse:ApiResponse
    {
        public IEnumerable<string> Errors { get; set; }
        public ApiValidationErrorResponse():base(400)//3shan validation error is null
        {
            
        }
    }
}
