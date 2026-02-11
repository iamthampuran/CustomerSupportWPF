using System;

namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }
}
