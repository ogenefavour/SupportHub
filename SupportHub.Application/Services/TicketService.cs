using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly IRepository<Agent> _agentRepository;
        private readonly ILogger<TicketService> _logger;

        public TicketService(
            IRepository<Ticket> ticketRepository,
            IRepository<Agent> agentRepository,
            ILogger<TicketService> logger)
        {
            _ticketRepository = ticketRepository;
            _agentRepository = agentRepository;
            _logger = logger;
        }

        public async Task<Ticket> CreateAsync(Ticket ticket)
        {
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;
            ticket.Status = TicketStatus.Open;
            ticket.Priority = TicketPriority.Medium;

            await _ticketRepository.AddAsync(ticket);
            _logger.LogInformation("Ticket created with ID {TicketId}", ticket.Id);
            return ticket;
        }

        public async Task<Ticket?> GetByIdAsync(int id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", id);
            }
            return ticket;
        }

        public async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return await _ticketRepository.GetAllAsync();
        }

        public async Task<Ticket> UpdateAsync(int id, Ticket ticket)
        {
            var existingTicket = await _ticketRepository.GetByIdAsync(id);
            if (existingTicket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", id);
                throw new KeyNotFoundException("Ticket not found.");
            }

            existingTicket.Title = ticket.Title;
            existingTicket.Description = ticket.Description;
            existingTicket.Category = ticket.Category;
            existingTicket.Priority = ticket.Priority;
            existingTicket.Status = ticket.Status;
            existingTicket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(existingTicket);
            _logger.LogInformation("Ticket with ID {TicketId} updated", id);
            return existingTicket;
        }

        public async Task DeleteAsync(int id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", id);
                throw new KeyNotFoundException("Ticket not found.");
            }

            await _ticketRepository.DeleteAsync(ticket);
            _logger.LogInformation("Ticket with ID {TicketId} deleted", id);
        }

        public async Task AssignAgentAsync(int ticketId, int agentId)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", ticketId);
                throw new KeyNotFoundException("Ticket not found.");
            }

            if (ticket.Status == TicketStatus.Closed)
            {
                throw new InvalidOperationException("Cannot assign an agent to a closed ticket.");
            }

            var agent = await _agentRepository.GetByIdAsync(agentId);
            if (agent == null)
            {
                _logger.LogWarning("Agent with ID {AgentId} not found", agentId);
                throw new KeyNotFoundException("Agent not found.");
            }

            ticket.AssignedAgentId = agentId;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(ticket);
            _logger.LogInformation("Assigned Agent ID {AgentId} to Ticket ID {TicketId}", agentId, ticketId);
        }

        public async Task UpdateStatusAsync(int ticketId, TicketStatus status)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", ticketId);
                throw new KeyNotFoundException("Ticket not found.");
            }

            ticket.Status = status;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(ticket);
            _logger.LogInformation("Updated status of Ticket ID {TicketId} to {Status}", ticketId, status);
        }

        public async Task UpdateCategoryAsync(int ticketId, TicketCategory category)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", ticketId);
                throw new KeyNotFoundException("Ticket not found.");
            }

            if (ticket.Status == TicketStatus.Resolved || ticket.Status == TicketStatus.Closed)
            {
                throw new InvalidOperationException("Cannot change category of a resolved or closed ticket.");
            }

            ticket.Category = category;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(ticket);
            _logger.LogInformation("Updated category of Ticket ID {TicketId} to {Category}", ticketId, category);
        }

        public async Task UpdatePriorityAsync(int ticketId, TicketPriority priority)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {TicketId} not found", ticketId);
                throw new KeyNotFoundException("Ticket not found.");
            }

            if (ticket.Status == TicketStatus.Resolved || ticket.Status == TicketStatus.Closed)
            {
                throw new InvalidOperationException("Cannot change priority of a resolved or closed ticket.");
            }

            ticket.Priority = priority;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(ticket);
            _logger.LogInformation("Updated priority of Ticket ID {TicketId} to {Priority}", ticketId, priority);
        }
    }
}