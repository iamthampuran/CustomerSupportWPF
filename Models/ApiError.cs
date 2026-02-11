using System.Collections.Generic;

namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// API error response model
    /// </summary>
    public class ApiErrorResponse
    {
        public List<ApiError> Errors { get; set; } = new();
    }

    public class ApiError
    {
        public string? Identifier { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
