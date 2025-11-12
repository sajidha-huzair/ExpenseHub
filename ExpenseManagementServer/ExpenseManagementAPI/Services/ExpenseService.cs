using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;
using ExpenseManagementAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagementAPI.Services
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseResponseDto>> GetExpensesAsync(int? userId = null, int? categoryId = null, 
            DateTime? startDate = null, DateTime? endDate = null, string? status = null);
        Task<IEnumerable<ExpenseResponseDto>> GetExpensesByManagerAsync(int managerId, int? categoryId = null, 
            DateTime? startDate = null, DateTime? endDate = null, string? status = null);
        Task<ExpenseResponseDto?> GetExpenseByIdAsync(int expenseId);
        Task<ExpenseResponseDto> CreateExpenseAsync(int userId, CreateExpenseDto dto);
        Task<ExpenseResponseDto?> UpdateExpenseAsync(int expenseId, int userId, string userRole, UpdateExpenseDto dto);
        Task<bool> DeleteExpenseAsync(int expenseId, int userId, string userRole);
        Task<bool> UpdateExpenseStatusAsync(int expenseId, string status);
        Task<ApprovalResult> ApproveExpenseAsync(int expenseId, int approverId, string? notes);
        Task<bool> RejectExpenseAsync(int expenseId, int approverId, string? notes);
        Task<bool> FinalizeApprovalAsync(int expenseId, int financeUserId);
        Task<Dictionary<string, object>> GetDashboardDataAsync(int userId, string role);
    }
    
    public class ExpenseService : IExpenseService
    {
        private readonly ApplicationDbContext _context;
        private readonly BudgetService _budgetService;
        
        public ExpenseService(ApplicationDbContext context, BudgetService budgetService)
        {
            _context = context;
            _budgetService = budgetService;
        }
        
        public async Task<IEnumerable<ExpenseResponseDto>> GetExpensesAsync(int? userId = null, 
            int? categoryId = null, DateTime? startDate = null, DateTime? endDate = null, string? status = null)
        {
            var query = _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .AsQueryable();
                
            if (userId.HasValue)
                query = query.Where(e => e.UserId == userId.Value);
                
            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);
                
            if (startDate.HasValue)
                query = query.Where(e => e.ExpenseDate >= startDate.Value);
                
            if (endDate.HasValue)
                query = query.Where(e => e.ExpenseDate <= endDate.Value);
                
            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);
                
            var expenses = await query.OrderByDescending(e => e.ExpenseDate).ToListAsync();
            
            return expenses.Select(e => new ExpenseResponseDto
            {
                ExpenseId = e.ExpenseId,
                UserId = e.UserId,
                UserName = e.User.Name,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                Amount = e.Amount,
                Description = e.Description,
                ExpenseDate = e.ExpenseDate,
                Status = e.Status,
                ReceiptUrl = e.ReceiptUrl,
                CreatedAt = e.CreatedAt,
                ApprovedByUserId = e.ApprovedByUserId,
                ApprovedAt = e.ApprovedAt,
                ApprovalNotes = e.ApprovalNotes
            });
        }
        
        public async Task<IEnumerable<ExpenseResponseDto>> GetExpensesByManagerAsync(int managerId, 
            int? categoryId = null, DateTime? startDate = null, DateTime? endDate = null, string? status = null)
        {
            // Get all employees under this manager
            var teamMemberIds = await _context.Users
                .Where(u => u.ManagerId == managerId)
                .Select(u => u.UserId)
                .ToListAsync();
            
            // Include manager's own expenses
            teamMemberIds.Add(managerId);
            
            var query = _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .Where(e => teamMemberIds.Contains(e.UserId))
                .AsQueryable();
                
            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);
                
            if (startDate.HasValue)
                query = query.Where(e => e.ExpenseDate >= startDate.Value);
                
            if (endDate.HasValue)
                query = query.Where(e => e.ExpenseDate <= endDate.Value);
                
            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);
                
            var expenses = await query.OrderByDescending(e => e.ExpenseDate).ToListAsync();
            
            return expenses.Select(e => new ExpenseResponseDto
            {
                ExpenseId = e.ExpenseId,
                UserId = e.UserId,
                UserName = e.User.Name,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                Amount = e.Amount,
                Description = e.Description,
                ExpenseDate = e.ExpenseDate,
                Status = e.Status,
                ReceiptUrl = e.ReceiptUrl,
                CreatedAt = e.CreatedAt,
                ApprovedByUserId = e.ApprovedByUserId,
                ApprovedAt = e.ApprovedAt,
                ApprovalNotes = e.ApprovalNotes
            });
        }
        
        public async Task<ExpenseResponseDto?> GetExpenseByIdAsync(int expenseId)
        {
            var expense = await _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);
                
            if (expense == null)
                return null;
                
            return new ExpenseResponseDto
            {
                ExpenseId = expense.ExpenseId,
                UserId = expense.UserId,
                UserName = expense.User.Name,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category.Name,
                Amount = expense.Amount,
                Description = expense.Description,
                ExpenseDate = expense.ExpenseDate,
                Status = expense.Status,
                ReceiptUrl = expense.ReceiptUrl,
                CreatedAt = expense.CreatedAt
            };
        }
        
        public async Task<ExpenseResponseDto> CreateExpenseAsync(int userId, CreateExpenseDto dto)
        {
            var expense = new Expense
            {
                UserId = userId,
                CategoryId = dto.CategoryId,
                Amount = dto.Amount,
                Description = dto.Description,
                ExpenseDate = dto.ExpenseDate,
                ReceiptUrl = dto.ReceiptUrl,
                Status = "Pending"
            };
            
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            
            // Reload with navigation properties
            await _context.Entry(expense).Reference(e => e.User).LoadAsync();
            await _context.Entry(expense).Reference(e => e.Category).LoadAsync();
            
            return new ExpenseResponseDto
            {
                ExpenseId = expense.ExpenseId,
                UserId = expense.UserId,
                UserName = expense.User.Name,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category.Name,
                Amount = expense.Amount,
                Description = expense.Description,
                ExpenseDate = expense.ExpenseDate,
                Status = expense.Status,
                ReceiptUrl = expense.ReceiptUrl,
                CreatedAt = expense.CreatedAt
            };
        }
        
        public async Task<ExpenseResponseDto?> UpdateExpenseAsync(int expenseId, int userId, 
            string userRole, UpdateExpenseDto dto)
        {
            var expense = await _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);
                
            if (expense == null)
                return null;
                
            // Only owner or manager/finance can update
            if (expense.UserId != userId && userRole != "Manager" && userRole != "Finance")
                return null;
                
            expense.CategoryId = dto.CategoryId;
            expense.Amount = dto.Amount;
            expense.Description = dto.Description;
            expense.ExpenseDate = dto.ExpenseDate;
            expense.ReceiptUrl = dto.ReceiptUrl;
            
            await _context.SaveChangesAsync();
            
            return new ExpenseResponseDto
            {
                ExpenseId = expense.ExpenseId,
                UserId = expense.UserId,
                UserName = expense.User.Name,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category.Name,
                Amount = expense.Amount,
                Description = expense.Description,
                ExpenseDate = expense.ExpenseDate,
                Status = expense.Status,
                ReceiptUrl = expense.ReceiptUrl,
                CreatedAt = expense.CreatedAt
            };
        }
        
        public async Task<bool> DeleteExpenseAsync(int expenseId, int userId, string userRole)
        {
            var expense = await _context.Expenses.FindAsync(expenseId);
            if (expense == null)
                return false;
                
            // Only owner or manager/finance can delete
            if (expense.UserId != userId && userRole != "Manager" && userRole != "Finance")
                return false;
                
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> UpdateExpenseStatusAsync(int expenseId, string status)
        {
            var expense = await _context.Expenses.FindAsync(expenseId);
            if (expense == null)
                return false;
                
            expense.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<Dictionary<string, object>> GetDashboardDataAsync(int userId, string role)
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            
            IQueryable<Expense> expensesQuery = _context.Expenses;
            
            // Filter based on role
            if (role == "Employee")
            {
                expensesQuery = expensesQuery.Where(e => e.UserId == userId);
            }
            
            var monthlyExpenses = await expensesQuery
                .Where(e => e.ExpenseDate >= startOfMonth && e.ExpenseDate <= endOfMonth)
                .ToListAsync();
                
            var totalExpenses = monthlyExpenses.Sum(e => e.Amount);
            
            var user = await _context.Users.FindAsync(userId);
            var monthlyBudget = user?.MonthlyBudget ?? 0;
            var remainingBudget = monthlyBudget - totalExpenses;
            
            var recentExpenses = await expensesQuery
                .Include(e => e.Category)
                .Include(e => e.User)
                .OrderByDescending(e => e.ExpenseDate)
                .Take(5)
                .Select(e => new ExpenseResponseDto
                {
                    ExpenseId = e.ExpenseId,
                    UserId = e.UserId,
                    UserName = e.User.Name,
                    CategoryId = e.CategoryId,
                    CategoryName = e.Category.Name,
                    Amount = e.Amount,
                    Description = e.Description,
                    ExpenseDate = e.ExpenseDate,
                    Status = e.Status,
                    ReceiptUrl = e.ReceiptUrl,
                    CreatedAt = e.CreatedAt
                })
                .ToListAsync();
                
            var expensesByCategory = await expensesQuery
                .Where(e => e.ExpenseDate >= startOfMonth && e.ExpenseDate <= endOfMonth)
                .Include(e => e.Category)
                .GroupBy(e => e.Category.Name)
                .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount) })
                .ToListAsync();
                
            return new Dictionary<string, object>
            {
                { "totalExpenses", totalExpenses },
                { "monthlyBudget", monthlyBudget },
                { "remainingBudget", remainingBudget },
                { "recentExpenses", recentExpenses },
                { "expensesByCategory", expensesByCategory }
            };
        }
        
        public async Task<ApprovalResult> ApproveExpenseAsync(int expenseId, int approverId, string? notes)
        {
            var expense = await _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);
            
            if (expense == null)
                return new ApprovalResult { Success = false };
            
            // Get the approver to check their role
            var approver = await _context.Users.FindAsync(approverId);
            if (approver == null)
                return new ApprovalResult { Success = false };
            
            // Check and reset budget if needed before approval
            await _budgetService.CheckAndResetBudgetAsync(expense.UserId);
            
            // If approver is a Manager, check if approving would exceed their team budget
            if (approver.Role == "Manager")
            {
                // Get current month budget status for the manager
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var budgetStatus = await _budgetService.GetBudgetStatusAsync(approverId, currentMonth, currentYear);
                
                // Check if approving this expense would exceed the budget
                var projectedUsed = budgetStatus.Used + expense.Amount;
                
                if (projectedUsed > budgetStatus.Budget)
                {
                    // Calculate the shortfall amount
                    var shortfall = projectedUsed - budgetStatus.Budget;
                    
                    // Set status to "Approved-Pending-Budget" - Manager approved but needs Finance budget allocation
                    expense.Status = "Approved-Pending-Budget";
                    expense.ApprovedByUserId = approverId;
                    expense.ApprovedAt = DateTime.UtcNow;
                    expense.ApprovalNotes = notes ?? "Approved by Manager - Awaiting budget allocation from Finance";
                    
                    await _context.SaveChangesAsync();
                    
                    return new ApprovalResult 
                    { 
                        Success = true, 
                        NeedsBudgetRequest = true,
                        ShortfallAmount = shortfall,
                        ExpenseAmount = expense.Amount,
                        ExpenseDescription = expense.Description,
                        CategoryName = expense.Category.Name,
                        CurrentBudget = budgetStatus.Budget,
                        CurrentUsed = budgetStatus.Used
                    };
                }
            }
            
            // If Finance or Manager with sufficient budget, fully approve
            expense.Status = "Approved";
            expense.ApprovedByUserId = approverId;
            expense.ApprovedAt = DateTime.UtcNow;
            expense.ApprovalNotes = notes;
            
            // Update budget usage after approval
            await _budgetService.UpdateBudgetUsedAsync(expense.UserId, expense.Amount);
            
            await _context.SaveChangesAsync();
            return new ApprovalResult { Success = true };
        }
        
        public async Task<bool> RejectExpenseAsync(int expenseId, int approverId, string? notes)
        {
            var expense = await _context.Expenses.FindAsync(expenseId);
            
            if (expense == null)
                return false;
                
            expense.Status = "Rejected";
            expense.ApprovedByUserId = approverId;
            expense.ApprovedAt = DateTime.UtcNow;
            expense.ApprovalNotes = notes ?? "Rejected";
            
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> FinalizeApprovalAsync(int expenseId, int financeUserId)
        {
            var expense = await _context.Expenses
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);
            
            if (expense == null)
                return false;
            
            // Only finalize expenses that are in "Approved-Pending-Budget" status
            if (expense.Status != "Approved-Pending-Budget")
                return false;
            
            // Change status to fully Approved
            expense.Status = "Approved";
            expense.ApprovalNotes = (expense.ApprovalNotes ?? "") + " | Budget allocated by Finance";
            
            // Update budget usage after final approval
            await _budgetService.UpdateBudgetUsedAsync(expense.UserId, expense.Amount);
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
