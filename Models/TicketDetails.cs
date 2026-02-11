using System;
using System.Collections.Generic;

namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Detailed ticket information including history
    /// </summary>
    public class TicketDetails
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? AssignedAdmin { get; set; }
        public List<TicketHistoryItem> History { get; set; } = new();
    }

    /// <summary>
    /// History item for a ticket (status change or comment)
    /// </summary>
    public class TicketHistoryItem
    {
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public string UpdatedByRole { get; set; } = string.Empty;
    }
}
