namespace Talabat_APIs.DTOs
{
    public class UserDto
    {
        //Response that will return from register or login endpoint
        public string  DisplayName { get; set; }
        public string  Email { get; set; }
        public string  Token { get; set; }
    }
}
