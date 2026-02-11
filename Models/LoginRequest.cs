namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Request model for login endpoint
    /// </summary>
    public class LoginRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
