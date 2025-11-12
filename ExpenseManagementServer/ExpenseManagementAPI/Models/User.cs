using System.ComponentModel.DataAnnotations;

namespace ExpenseManagementAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "Employee"; // Manager, Employee, Finance
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public decimal MonthlyBudget { get; set; } = 0;
        
        public decimal MonthlyBudgetUsed { get; set; } = 0;
        
        public DateTime BudgetLastResetDate { get; set; } = DateTime.UtcNow;
        
        public bool IsFinanceManaged { get; set; } = false; // True for Managers (Finance sets their budget)
        
        public bool IsActive { get; set; } = true;
        
        // Manager assignment - null for Managers and Finance, has value for Employees
        public int? ManagerId { get; set; }
        
        // Navigation properties
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
