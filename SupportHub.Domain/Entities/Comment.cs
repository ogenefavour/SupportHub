using System;
using System.ComponentModel.DataAnnotations;

namespace SupportHub.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }

        public int? AgentId { get; set; }
        public int? CustomerId { get; set; }

        [Required]
        public string Body { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Ticket Ticket { get; set; } = null!;
        public Agent? Agent { get; set; }
        public Customer? Customer { get; set; }
    }
}