namespace CustomerSupportWPF.Models
{
    /// <summary>
    /// Request model for creating a new ticket
    /// </summary>
    public class CreateTicketRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } // 0=Low, 1=Medium, 2=High
    }
}
