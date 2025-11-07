using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Entities
{
    public class Reminder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InvoiceId { get; set; }

        [Required]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public bool IsSent { get; set; } = false;

        [MaxLength(500)]
        public string? ErrorMessage { get; set; }

        // Navigation
        [ForeignKey(nameof(InvoiceId))]
        public Invoice Invoice { get; set; } = null!;
    }

}
