namespace AuthApi.Models
{
    public class AuthModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
     
    }
    public class AuthRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class AuthResponse
    {
        public string? Token { get; set; }
        public DateTime Expiration { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}