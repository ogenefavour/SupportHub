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
    public class CommentService : ICommentService
    {
        private readonly IRepository<Comment> _commentRepository;
        private readonly IRepository<Ticket> _ticketRepository;
        private readonly ILogger<CommentService> _logger;

        public CommentService(
            IRepository<Comment> commentRepository,
            IRepository<Ticket> ticketRepository,
            ILogger<CommentService> logger)
        {
            _commentRepository = commentRepository;
            _ticketRepository = ticketRepository;
            _logger = logger;
        }

        public async Task<Comment> CreateAsync(Comment comment)
        {
            if (string.IsNullOrWhiteSpace(comment.Body))
            {
                throw new ArgumentException("Comment body cannot be empty.");
            }

            var ticket = await _ticketRepository.GetByIdAsync(comment.TicketId);
            if (ticket == null)
            {
                throw new KeyNotFoundException("Ticket not found.");
            }

            if (ticket.Status == TicketStatus.Closed)
            {
                throw new InvalidOperationException("Cannot add comments to a closed ticket.");
            }

            comment.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.AddAsync(comment);
            _logger.LogInformation("Comment created with ID {CommentId} for Ticket ID {TicketId}", comment.Id, comment.TicketId);
            return comment;
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("Comment with ID {CommentId} not found", id);
            }
            return comment;
        }

        public async Task<IEnumerable<Comment>> GetAllAsync()
        {
            return await _commentRepository.GetAllAsync();
        }

        public async Task<Comment> UpdateAsync(int id, Comment comment)
        {
            var existingComment = await _commentRepository.GetByIdAsync(id);
            if (existingComment == null)
            {
                _logger.LogWarning("Comment with ID {CommentId} not found", id);
                throw new KeyNotFoundException("Comment not found.");
            }

            existingComment.Body = comment.Body;
            await _commentRepository.UpdateAsync(existingComment);
            _logger.LogInformation("Comment with ID {CommentId} updated", id);
            return existingComment;
        }

        public async Task DeleteAsync(int id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("Comment with ID {CommentId} not found", id);
                throw new KeyNotFoundException("Comment not found.");
            }

            await _commentRepository.DeleteAsync(comment);
            _logger.LogInformation("Comment with ID {CommentId} deleted", id);
        }
    }
}