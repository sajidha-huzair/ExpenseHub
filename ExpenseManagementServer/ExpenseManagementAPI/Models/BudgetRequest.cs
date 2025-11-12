using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManagementAPI.Models
{
    public class BudgetRequest
    {
        [Key]
        public int BudgetRequestId { get; set; }
        
        [Required]
        public int RequesterId { get; set; } // Manager requesting increase
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RequestedAmount { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int? ReviewedByUserId { get; set; }
        
        public DateTime? ReviewedAt { get; set; }
        
        [MaxLength(500)]
        public string? ReviewNotes { get; set; }
        
        // Navigation properties
        [ForeignKey("RequesterId")]
        public User Requester { get; set; } = null!;
        
        [ForeignKey("ReviewedByUserId")]
        public User? ReviewedBy { get; set; }
    }
}
