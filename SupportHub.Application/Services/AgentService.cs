using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;

namespace SupportHub.Application.Services
{
    public class AgentService : IAgentService
    {
        private readonly IRepository<Agent> _agentRepository;
        private readonly ILogger<AgentService> _logger;

        public AgentService(IRepository<Agent> agentRepository, ILogger<AgentService> logger)
        {
            _agentRepository = agentRepository;
            _logger = logger;
        }

        public async Task<Agent> CreateAsync(Agent agent)
        {
            if (string.IsNullOrWhiteSpace(agent.DisplayName) || string.IsNullOrWhiteSpace(agent.Email))
            {
                throw new ArgumentException("DisplayName and Email are required.");
            }

            agent.CreatedAt = DateTime.UtcNow;
            await _agentRepository.AddAsync(agent);
            _logger.LogInformation("Agent created with ID {AgentId}", agent.Id);
            return agent;
        }

        public async Task<Agent?> GetByIdAsync(int id)
        {
            var agent = await _agentRepository.GetByIdAsync(id);
            if (agent == null)
            {
                _logger.LogWarning("Agent with ID {AgentId} not found", id);
            }
            return agent;
        }

        public async Task<IEnumerable<Agent>> GetAllAsync()
        {
            return await _agentRepository.GetAllAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var agent = await _agentRepository.GetByIdAsync(id);
            if (agent == null)
            {
                _logger.LogWarning("Agent with ID {AgentId} not found", id);
                throw new KeyNotFoundException("Agent not found.");
            }

            await _agentRepository.DeleteAsync(agent);
            _logger.LogInformation("Agent with ID {AgentId} deleted", id);
        }
    }
}