using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Entities
{
    public class InvoiceItem
    {
            [Key]
            public int Id { get; set; }

            [Required]
            public int InvoiceId { get; set; }

            [Required]
            public int ProductId { get; set; }

            [Required]
            [MaxLength(200)]
            public string ProductName { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? Description { get; set; }

            [Required]
            [Column(TypeName = "decimal(18,2)")]
            public decimal Quantity { get; set; }

            [Required]
            [Column(TypeName = "decimal(18,2)")]
            public decimal UnitPrice { get; set; }

            [Required]
            [Column(TypeName = "decimal(5,2)")]
            public decimal GstRate { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal GstAmount { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal LineTotal { get; set; }
        // Navigation
        [ForeignKey(nameof(InvoiceId))]
        public Invoice Invoice { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

    }

}
}
