using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SupportHub.Domain.Enums;

namespace SupportHub.Domain.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? AssignedAgentId { get; set; }

        [Required]
        public TicketCategory Category { get; set; }

        [Required]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public Agent? AssignedAgent { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}