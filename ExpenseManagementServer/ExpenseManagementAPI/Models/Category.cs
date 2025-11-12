using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementAPI.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation property
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
