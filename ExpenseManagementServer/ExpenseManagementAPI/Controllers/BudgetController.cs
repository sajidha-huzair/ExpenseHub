using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;
using ExpenseManagementAPI.Services;
using System.Security.Claims;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BudgetController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly BudgetService _budgetService;
        
        public BudgetController(ApplicationDbContext context, BudgetService budgetService)
        {
            _context = context;
            _budgetService = budgetService;
        }
        
        [HttpGet("status")]
        public async Task<IActionResult> GetBudgetStatus([FromQuery] int? month, [FromQuery] int? year)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var targetMonth = month ?? DateTime.Now.Month;
            var targetYear = year ?? DateTime.Now.Year;
            
            var status = await _budgetService.GetBudgetStatusAsync(userId, targetMonth, targetYear);
            
            return Ok(status);
        }
        
        [HttpGet("history")]
        public async Task<IActionResult> GetBudgetHistory([FromQuery] int months = 12)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var history = await _budgetService.GetBudgetHistoryAsync(userId, months);
            
            return Ok(history);
        }
        
        [HttpPost("request")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> RequestBudgetIncrease([FromBody] BudgetRequestDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var budgetRequest = new BudgetRequest
            {
                RequesterId = userId,
                RequestedAmount = dto.RequestedAmount,
                Reason = dto.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };
            
            _context.BudgetRequests.Add(budgetRequest);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Budget increase request submitted successfully", requestId = budgetRequest.BudgetRequestId });
        }
        
        [HttpGet("requests")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> GetBudgetRequests([FromQuery] string? status)
        {
            IQueryable<BudgetRequest> query = _context.BudgetRequests
                .Include(br => br.Requester)
                .Include(br => br.ReviewedBy);
            
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(br => br.Status == status);
            }
            
            var requests = await query
                .OrderByDescending(br => br.CreatedAt)
                .Select(br => new
                {
                    br.BudgetRequestId,
                    br.RequesterId,
                    RequesterName = br.Requester.Name,
                    br.RequestedAmount,
                    br.Reason,
                    br.Status,
                    br.CreatedAt,
                    br.ReviewedByUserId,
                    ReviewedByName = br.ReviewedBy != null ? br.ReviewedBy.Name : null,
                    br.ReviewedAt,
                    br.ReviewNotes
                })
                .ToListAsync();
            
            return Ok(requests);
        }
        
        [HttpPut("requests/{id}/approve")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> ApproveBudgetRequest(int id, [FromBody] ReviewBudgetRequestDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var request = await _context.BudgetRequests
                .Include(br => br.Requester)
                .FirstOrDefaultAsync(br => br.BudgetRequestId == id);
            
            if (request == null)
                return NotFound(new { message = "Budget request not found" });
            
            if (request.Status != "Pending")
                return BadRequest(new { message = "Request has already been reviewed" });
            
            // Get Finance user's budget (organizational total)
            var financeUser = await _context.Users.FindAsync(userId);
            if (financeUser == null || financeUser.Role != "Finance")
                return BadRequest(new { message = "Finance user not found" });
            
            // Check if approving would exceed organizational budget
            var manager = request.Requester;
            var newManagerBudget = manager.MonthlyBudget + request.RequestedAmount;
            
            // Single manager budget cannot exceed total org budget
            if (newManagerBudget > financeUser.MonthlyBudget)
            {
                return BadRequest(new { 
                    message = $"Requested budget increase would result in manager budget (${newManagerBudget:N2}) exceeding organizational budget (${financeUser.MonthlyBudget:N2})" 
                });
            }
            
            // Calculate sum of all managers' budgets (including this increase)
            var allManagersBudgetSum = await _context.Users
                .Where(u => u.Role == "Manager" && u.UserId != manager.UserId)
                .SumAsync(u => u.MonthlyBudget);
            
            var totalAllocated = allManagersBudgetSum + newManagerBudget;
            
            if (totalAllocated > financeUser.MonthlyBudget)
            {
                var available = financeUser.MonthlyBudget - allManagersBudgetSum - manager.MonthlyBudget;
                return BadRequest(new { 
                    message = $"Approving this request would cause total manager budgets (${totalAllocated:N2}) to exceed organizational budget (${financeUser.MonthlyBudget:N2}). Available: ${available:N2}" 
                });
            }
            
            // Update request status
            request.Status = "Approved";
            request.ReviewedByUserId = userId;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewNotes = dto.Notes;
            
            // Increase manager's budget
            manager.MonthlyBudget += request.RequestedAmount;
            
            // Also increase finance user's budget used tracking (not the budget itself)
            financeUser.MonthlyBudgetUsed += request.RequestedAmount;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Budget request approved successfully" });
        }
        
        [HttpPut("requests/{id}/reject")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> RejectBudgetRequest(int id, [FromBody] ReviewBudgetRequestDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var request = await _context.BudgetRequests.FindAsync(id);
            
            if (request == null)
                return NotFound(new { message = "Budget request not found" });
            
            if (request.Status != "Pending")
                return BadRequest(new { message = "Request has already been reviewed" });
            
            request.Status = "Rejected";
            request.ReviewedByUserId = userId;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewNotes = dto.Notes;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Budget request rejected" });
        }
        
        [HttpGet("manager-status/{managerId}")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> GetManagerBudgetStatus(int managerId, [FromQuery] int? month, [FromQuery] int? year)
        {
            var manager = await _context.Users.FindAsync(managerId);
            if (manager == null || manager.Role != "Manager")
                return NotFound(new { message = "Manager not found" });
            
            var targetMonth = month ?? DateTime.Now.Month;
            var targetYear = year ?? DateTime.Now.Year;
            
            var status = await _budgetService.GetBudgetStatusAsync(managerId, targetMonth, targetYear);
            
            return Ok(status);
        }
    }
    
    public class BudgetRequestDto
    {
        public decimal RequestedAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
    
    public class ReviewBudgetRequestDto
    {
        public string? Notes { get; set; }
    }
}
