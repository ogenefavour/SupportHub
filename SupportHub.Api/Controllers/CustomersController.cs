using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SupportHub.Domain.Enums;
using SupportHub.Domain.Entities;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name) || string.IsNullOrWhiteSpace(customer.Email))
            return BadRequest("Name and Email are required.");

        try
        {
            var created = await _customerService.CreateAsync(customer);
            _logger.LogInformation("Customer created: {@Customer}", created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error while creating customer.");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Unique constraint violation while creating customer.");
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer == null)
            return NotFound();
        return Ok(customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
    {
        try
        {
            var updated = await _customerService.UpdateAsync(id, customer);
            _logger.LogInformation("Customer updated: {@Customer}", updated);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Customer with ID {CustomerId} not found.", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Unique constraint violation while updating customer.");
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _customerService.DeleteAsync(id);
            _logger.LogInformation("Customer deleted: {CustomerId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Customer with ID {CustomerId} not found.", id);
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id}/tickets")]
    public async Task<IActionResult> GetTickets(int id)
    {
        var tickets = await _customerService.GetTicketsAsync(id);
        return Ok(tickets);
    }

}