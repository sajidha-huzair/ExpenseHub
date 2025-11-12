using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;

namespace ExpenseManagementAPI.Services
{
    public class BudgetService
    {
        private readonly ApplicationDbContext _context;
        
        public BudgetService(ApplicationDbContext context)
        {
            _context = context;
        }
        
        /// <summary>
        /// Checks if user's budget needs to be reset and resets if necessary
        /// </summary>
        public async Task CheckAndResetBudgetAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;
            
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            var lastResetMonth = user.BudgetLastResetDate.Month;
            var lastResetYear = user.BudgetLastResetDate.Year;
            
            // Reset if it's a new month
            if (currentMonth != lastResetMonth || currentYear != lastResetYear)
            {
                user.MonthlyBudgetUsed = 0;
                user.BudgetLastResetDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
        
        /// <summary>
        /// Gets budget status for a specific month and year
        /// Handles different logic for Employee, Manager, and Finance roles
        /// Finance budget = Total org budget, allocated to managers
        /// Manager budget = Allocated from Finance, includes team
        /// Employee budget = Independent, self-managed
        /// </summary>
        public async Task<BudgetStatusDto> GetBudgetStatusAsync(int userId, int month, int year)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");
            
            decimal totalExpenses = 0;
            decimal budget = user.MonthlyBudget;
            
            // Calculate expenses based on role
            if (user.Role == "Finance")
            {
                // Finance sees ALL users' expenses (entire organization)
                totalExpenses = await _context.Expenses
                    .Where(e => e.ExpenseDate.Month == month 
                        && e.ExpenseDate.Year == year
                        && e.Status == "Approved")
                    .SumAsync(e => (decimal?)e.Amount) ?? 0;
                
                // Finance budget is their own (represents total org budget)
                // Managers and Employees spend from this pool
                budget = user.MonthlyBudget;
            }
            else if (user.Role == "Manager")
            {
                // Manager sees their own expenses + their team's expenses
                var teamMemberIds = await _context.Users
                    .Where(u => u.ManagerId == userId)
                    .Select(u => u.UserId)
                    .ToListAsync();
                
                // Add manager's own ID to the list
                teamMemberIds.Add(userId);
                
                totalExpenses = await _context.Expenses
                    .Where(e => teamMemberIds.Contains(e.UserId)
                        && e.ExpenseDate.Month == month 
                        && e.ExpenseDate.Year == year
                        && e.Status == "Approved")
                    .SumAsync(e => (decimal?)e.Amount) ?? 0;
                
                // Manager's budget is allocated by Finance (includes team budgets)
                // This is their portion of the Finance budget
                budget = user.MonthlyBudget;
            }
            else // Employee
            {
                // Employee sees only their own expenses
                totalExpenses = await _context.Expenses
                    .Where(e => e.UserId == userId 
                        && e.ExpenseDate.Month == month 
                        && e.ExpenseDate.Year == year
                        && e.Status == "Approved")
                    .SumAsync(e => (decimal?)e.Amount) ?? 0;
                
                // Employee budget is self-managed, independent
                budget = user.MonthlyBudget;
            }
            
            // If checking current month, ensure budget is reset if needed
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            
            if (month == currentMonth && year == currentYear && user.Role == "Employee")
            {
                await CheckAndResetBudgetAsync(userId);
                user = await _context.Users.FindAsync(userId);
                budget = user!.MonthlyBudget;
            }
            
            var remaining = budget - totalExpenses;
            var percentUsed = budget > 0 ? (totalExpenses / budget) * 100 : 0;
            
            string status;
            // If budget is 0 or not set, and there are expenses, it's over budget
            if (budget == 0 && totalExpenses > 0)
                status = "OverBudget";
            else if (percentUsed >= 100)
                status = "OverBudget";
            else if (percentUsed >= 90)
                status = "NearLimit";
            else if (percentUsed >= 70)
                status = "ApproachingLimit";
            else
                status = "WithinBudget";
            
            return new BudgetStatusDto
            {
                Budget = budget,
                Used = totalExpenses,
                Remaining = remaining,
                PercentUsed = Math.Round(percentUsed, 2),
                Status = status,
                Month = month,
                Year = year,
                IsFinanceManaged = user.IsFinanceManaged
            };
        }
        
        /// <summary>
        /// Updates budget used amount after expense approval
        /// </summary>
        public async Task UpdateBudgetUsedAsync(int userId, decimal amount)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;
            
            await CheckAndResetBudgetAsync(userId);
            
            user.MonthlyBudgetUsed += amount;
            await _context.SaveChangesAsync();
        }
        
        /// <summary>
        /// Checks if user can afford an expense within their budget
        /// </summary>
        public async Task<bool> CanAffordExpenseAsync(int userId, decimal amount)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;
            
            await CheckAndResetBudgetAsync(userId);
            
            var remaining = user.MonthlyBudget - user.MonthlyBudgetUsed;
            return remaining >= amount;
        }
        
        /// <summary>
        /// Gets budget history for the past 12 months
        /// </summary>
        public async Task<List<BudgetStatusDto>> GetBudgetHistoryAsync(int userId, int months = 12)
        {
            var history = new List<BudgetStatusDto>();
            var currentDate = DateTime.Now;
            
            for (int i = 0; i < months; i++)
            {
                var date = currentDate.AddMonths(-i);
                var status = await GetBudgetStatusAsync(userId, date.Month, date.Year);
                history.Add(status);
            }
            
            return history;
        }
    }
    
    public class BudgetStatusDto
    {
        public decimal Budget { get; set; }
        public decimal Used { get; set; }
        public decimal Remaining { get; set; }
        public decimal PercentUsed { get; set; }
        public string Status { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public bool IsFinanceManaged { get; set; }
    }
}
