using System;

namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Represents a support ticket
    /// </summary>
    public class Ticket
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? AssignedTo { get; set; }
    }
}
