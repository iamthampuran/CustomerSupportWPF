using System;

namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Request model for updating a ticket
    /// </summary>
    public class UpdateTicketRequest
    {
        public Guid TicketId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; }
        public string? Status { get; set; }
        public Guid? AssignedAdminId { get; set; }
    }
}
