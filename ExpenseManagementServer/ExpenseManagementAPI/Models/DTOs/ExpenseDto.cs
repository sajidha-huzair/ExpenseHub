using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementAPI.Models.DTOs
{
    public class CreateExpenseDto
    {
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime ExpenseDate { get; set; }
        
        public string? ReceiptUrl { get; set; }
    }
    
    public class UpdateExpenseDto
    {
        public int CategoryId { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        public DateTime ExpenseDate { get; set; }
        
        public string? ReceiptUrl { get; set; }
    }
    
    public class ExpenseResponseDto
    {
        public int ExpenseId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime ExpenseDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ReceiptUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ApprovedByUserId { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovalNotes { get; set; }
    }
    
    public class ApprovalDto
    {
        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
