using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CustomerSupportWPF.Models;

namespace CustomerSupportWPF.Services
{
    /// <summary>
    /// Service for ticket management operations
    /// </summary>
    public class TicketService
    {
        private readonly ApiService _apiService;

        public TicketService(ApiService apiService)
        {
            _apiService = apiService;
        }

        /// <summary>
        /// Get all tickets (role-based)
        /// </summary>
        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            var tickets = await _apiService.GetAsync<List<Ticket>>("ticket");
            return tickets ?? new List<Ticket>();
        }

        /// <summary>
        /// Get ticket by ID with full details
        /// </summary>
        public async Task<TicketDetails?> GetTicketByIdAsync(Guid ticketId)
        {
            var ticket = await _apiService.GetAsync<TicketDetails>($"ticket/{ticketId}");
            return ticket;
        }

        /// <summary>
        /// Create new ticket
        /// </summary>
        public async Task<string> CreateTicketAsync(CreateTicketRequest request)
        {
            var ticketId = await _apiService.PostAsync("ticket/create", request);
            return ticketId;
        }

        /// <summary>
        /// Update existing ticket
        /// </summary>
        public async Task<string> UpdateTicketAsync(Guid ticketId, UpdateTicketRequest request)
        {
            var result = await _apiService.PutAsync($"ticket/update/{ticketId}", request);
            return result;
        }

        /// <summary>
        /// Delete ticket (admin only)
        /// </summary>
        public async Task<string> DeleteTicketAsync(Guid ticketId)
        {
            var result = await _apiService.DeleteAsync($"ticket/delete/{ticketId}");
            return result;
        }

        /// <summary>
        /// Add comment to ticket
        /// </summary>
        public async Task<string> AddCommentAsync(Guid ticketId, string comment, string currentStatus, Guid? assignedAdminId)
        {
            // Get current ticket details
            var ticket = await GetTicketByIdAsync(ticketId);
            if (ticket == null) return string.Empty;

            // Create update request with comment (comments are added via update endpoint)
            var updateRequest = new UpdateTicketRequest
            {
                TicketId = ticketId,
                Subject = ticket.Subject,
                Description = ticket.Description + "\n\n--- Comment ---\n" + comment,
                Priority = ConvertPriorityToInt(ticket.Priority),
                Status = currentStatus,
                AssignedAdminId = assignedAdminId
            };

            return await UpdateTicketAsync(ticketId, updateRequest);
        }

        /// <summary>
        /// Convert priority string to integer
        /// </summary>
        private int ConvertPriorityToInt(string priority)
        {
            return priority switch
            {
                "Low" => 0,
                "Medium" => 1,
                "High" => 2,
                _ => 1
            };
        }
    }
}
