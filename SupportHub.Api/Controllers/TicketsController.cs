using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

[ApiController]
[Route("api/v1/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Ticket ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.Title) || string.IsNullOrWhiteSpace(ticket.Description))
            return BadRequest("Title and Description are required.");

        var created = await _ticketService.CreateAsync(ticket);
        _logger.LogInformation("Ticket created: {@Ticket}", created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket == null)
            return NotFound();
        return Ok(ticket);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketService.GetAllAsync();
        return Ok(tickets);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Ticket ticket)
    {
        var updated = await _ticketService.UpdateAsync(id, ticket);
        _logger.LogInformation("Ticket updated: {@Ticket}", updated);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _ticketService.DeleteAsync(id);
        _logger.LogInformation("Ticket deleted: {TicketId}", id);
        return NoContent();
    }

    [HttpPost("{ticketId}/assign/{agentId}")]
    public async Task<IActionResult> AssignAgent(int ticketId, int agentId)
    {
        try
        {
            await _ticketService.AssignAgentAsync(ticketId, agentId);
            _logger.LogInformation("Assigned Agent ID {AgentId} to Ticket ID {TicketId}", agentId, ticketId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Error assigning agent to ticket.");
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error while assigning agent to ticket.");
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] TicketStatus status)
    {
        try
        {
            await _ticketService.UpdateStatusAsync(id, status);
            _logger.LogInformation("Updated status of Ticket ID {TicketId} to {Status}", id, status);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Ticket with ID {TicketId} not found.", id);
            return NotFound(ex.Message);
        }
    }

    [HttpPatch("{id}/category")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] TicketCategory category)
    {
        try
        {
            await _ticketService.UpdateCategoryAsync(id, category);
            _logger.LogInformation("Updated category of Ticket ID {TicketId} to {Category}", id, category);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Ticket with ID {TicketId} not found.", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error while updating category for Ticket ID {TicketId}.", id);
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/priority")]
    public async Task<IActionResult> UpdatePriority(int id, [FromBody] TicketPriority priority)
    {
        try
        {
            await _ticketService.UpdatePriorityAsync(id, priority);
            _logger.LogInformation("Updated priority of Ticket ID {TicketId} to {Priority}", id, priority);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Ticket with ID {TicketId} not found.", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error while updating priority for Ticket ID {TicketId}.", id);
            return BadRequest(ex.Message);
        }
    }
}