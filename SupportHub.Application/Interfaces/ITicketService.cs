using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Application.Interfaces
{
    public interface ITicketService
    {
        Task<Ticket> CreateAsync(Ticket ticket);
        Task<Ticket?> GetByIdAsync(int id);
        Task<IEnumerable<Ticket>> GetAllAsync();
        Task<Ticket> UpdateAsync(int id, Ticket ticket);
        Task DeleteAsync(int id);
        Task AssignAgentAsync(int ticketId, int agentId);
        Task UpdateStatusAsync(int ticketId, TicketStatus status);
        Task UpdateCategoryAsync(int ticketId, TicketCategory category);
        Task UpdatePriorityAsync(int ticketId, TicketPriority priority);
    }
}