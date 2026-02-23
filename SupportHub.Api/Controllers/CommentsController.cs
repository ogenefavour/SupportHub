using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SupportHub.Application.Interfaces;
using SupportHub.Domain.Entities;

[ApiController]
[Route("api/v1/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Comment comment)
    {
        if (string.IsNullOrWhiteSpace(comment.Body))
            return BadRequest("Comment body cannot be empty.");

        try
        {
            var created = await _commentService.CreateAsync(comment);
            _logger.LogInformation("Comment created: {@Comment}", created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Ticket with ID {TicketId} not found for comment.", comment.TicketId);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error while creating comment for Ticket ID {TicketId}.", comment.TicketId);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var comment = await _commentService.GetByIdAsync(id);
        if (comment == null)
            return NotFound();
        return Ok(comment);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var comments = await _commentService.GetAllAsync();
        return Ok(comments);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Comment comment)
    {
        if (string.IsNullOrWhiteSpace(comment.Body))
            return BadRequest("Comment body cannot be empty.");

        var updated = await _commentService.UpdateAsync(id, comment);
        _logger.LogInformation("Comment updated: {@Comment}", updated);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _commentService.DeleteAsync(id);
            _logger.LogInformation("Comment deleted: {CommentId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Comment with ID {CommentId} not found.", id);
            return NotFound(ex.Message);
        }
    }
}