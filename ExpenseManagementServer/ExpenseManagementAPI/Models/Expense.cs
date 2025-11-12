using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManagementAPI.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime ExpenseDate { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        
        public string? ReceiptUrl { get; set; }
        
        public int? ApprovedByUserId { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        
        [MaxLength(500)]
        public string? ApprovalNotes { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        
        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = null!;
    }
}
