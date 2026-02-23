using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;

[ApiController]
[Route("api/v1/[controller]")]
public class AgentsController : ControllerBase
{
    private readonly IAgentService _agentService;
    private readonly ILogger<AgentsController> _logger;

    public AgentsController(IAgentService agentService, ILogger<AgentsController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Agent agent)
    {
        if (string.IsNullOrWhiteSpace(agent.DisplayName) || string.IsNullOrWhiteSpace(agent.Email))
            return BadRequest("DisplayName and Email are required.");

        try
        {
            var created = await _agentService.CreateAsync(agent);
            _logger.LogInformation("Agent created: {@Agent}", created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Unique constraint violation while creating agent.");
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var agent = await _agentService.GetByIdAsync(id);
        if (agent == null)
            return NotFound();
        return Ok(agent);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var agents = await _agentService.GetAllAsync();
        return Ok(agents);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _agentService.DeleteAsync(id);
            _logger.LogInformation("Agent deleted: {AgentId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Agent with ID {AgentId} not found.", id);
            return NotFound(ex.Message);
        }
    }
}