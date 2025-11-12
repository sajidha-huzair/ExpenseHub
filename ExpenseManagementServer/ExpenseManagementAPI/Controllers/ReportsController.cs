using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using System.Security.Claims;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet("by-category")]
        public async Task<IActionResult> GetExpensesByCategory([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? status)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            // Set default dates if not provided
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;
            
            IQueryable<Models.Expense> query = _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.ExpenseDate >= start && e.ExpenseDate <= end);
            
            // Filter by status if provided
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(e => e.Status == status);
            }
            
            // Filter based on role
            if (role == "Employee")
            {
                query = query.Where(e => e.UserId == currentUserId);
            }
            else if (role == "Manager")
            {
                // Managers see their team's expenses
                var teamMemberIds = await _context.Users
                    .Where(u => u.ManagerId == currentUserId)
                    .Select(u => u.UserId)
                    .ToListAsync();
                
                teamMemberIds.Add(currentUserId); // Include manager's own expenses
                query = query.Where(e => teamMemberIds.Contains(e.UserId));
            }
            // Finance sees all
            
            var categoryData = await query
                .GroupBy(e => new { e.CategoryId, CategoryName = e.Category.Name })
                .Select(g => new
                {
                    categoryName = g.Key.CategoryName,
                    totalAmount = g.Sum(e => e.Amount),
                    expenseCount = g.Count()
                })
                .OrderByDescending(x => x.totalAmount)
                .ToListAsync();
            
            return Ok(categoryData);
        }
        
        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyExpenses([FromQuery] int? year)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            var targetYear = year ?? DateTime.Now.Year;
            
            IQueryable<Models.Expense> query = _context.Expenses
                .Where(e => e.ExpenseDate.Year == targetYear);
            
            // Filter based on role
            if (role == "Employee")
            {
                query = query.Where(e => e.UserId == currentUserId);
            }
            else if (role == "Manager")
            {
                // Managers see their team's expenses
                var teamMemberIds = await _context.Users
                    .Where(u => u.ManagerId == currentUserId)
                    .Select(u => u.UserId)
                    .ToListAsync();
                
                teamMemberIds.Add(currentUserId);
                query = query.Where(e => teamMemberIds.Contains(e.UserId));
            }
            // Finance sees all
            
            var monthlyData = await query
                .GroupBy(e => e.ExpenseDate.Month)
                .Select(g => new
                {
                    month = g.Key,
                    totalAmount = g.Sum(e => e.Amount),
                    count = g.Count()
                })
                .OrderBy(x => x.month)
                .ToListAsync();
            
            // Create array with all 12 months (fill missing months with 0)
            var result = Enumerable.Range(1, 12).Select(month =>
            {
                var data = monthlyData.FirstOrDefault(m => m.month == month);
                return new
                {
                    month = new DateTime(targetYear, month, 1).ToString("MMM"),
                    totalAmount = data?.totalAmount ?? 0,
                    count = data?.count ?? 0
                };
            }).ToList();
            
            return Ok(result);
        }
        
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> GetUserExpenses(int userId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            // Managers can only view their team members
            if (role == "Manager")
            {
                var isTeamMember = await _context.Users
                    .AnyAsync(u => u.UserId == userId && (u.ManagerId == currentUserId || u.UserId == currentUserId));
                
                if (!isTeamMember)
                    return Forbid();
            }
            
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;
            
            var expenses = await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == userId && e.ExpenseDate >= start && e.ExpenseDate <= end)
                .Select(e => new
                {
                    e.ExpenseId,
                    Date = e.ExpenseDate,
                    e.Amount,
                    e.Description,
                    CategoryName = e.Category.Name,
                    e.Status
                })
                .OrderByDescending(e => e.Date)
                .ToListAsync();
            
            var summary = new
            {
                totalAmount = expenses.Sum(e => e.Amount),
                totalCount = expenses.Count,
                expenses = expenses
            };
            
            return Ok(summary);
        }
        
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            IQueryable<Models.Expense> query = _context.Expenses;
            
            // Filter based on role
            if (role == "Employee")
            {
                query = query.Where(e => e.UserId == currentUserId);
            }
            else if (role == "Manager")
            {
                // Managers see their team's expenses
                var teamMemberIds = await _context.Users
                    .Where(u => u.ManagerId == currentUserId)
                    .Select(u => u.UserId)
                    .ToListAsync();
                
                teamMemberIds.Add(currentUserId);
                query = query.Where(e => teamMemberIds.Contains(e.UserId));
            }
            // Finance sees all
            
            var thisMonth = DateTime.Now.Month;
            var thisYear = DateTime.Now.Year;
            
            var summary = new
            {
                totalExpenses = await query.CountAsync(),
                totalAmount = await query.SumAsync(e => (decimal?)e.Amount) ?? 0,
                thisMonthAmount = await query
                    .Where(e => e.ExpenseDate.Month == thisMonth && e.ExpenseDate.Year == thisYear)
                    .SumAsync(e => (decimal?)e.Amount) ?? 0,
                pendingCount = await query.Where(e => e.Status == "Pending").CountAsync(),
                approvedCount = await query.Where(e => e.Status == "Approved").CountAsync(),
                rejectedCount = await query.Where(e => e.Status == "Rejected").CountAsync()
            };
            
            return Ok(summary);
        }
    }
}
