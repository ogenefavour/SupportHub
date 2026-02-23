using SupportHub.Domain.Entities;

namespace SupportHub.Application.Interfaces
{
    public interface IAgentService
    {
        Task<Agent> CreateAsync(Agent agent);
        Task<Agent?> GetByIdAsync(int id);
        Task<IEnumerable<Agent>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}