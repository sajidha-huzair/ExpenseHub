using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpenseManagementAPI.Models.DTOs;
using ExpenseManagementAPI.Services;
using System.Security.Claims;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        
        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }
        
        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }
        
        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetExpenses(
            [FromQuery] int? categoryId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string? status = null)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            
            IEnumerable<ExpenseResponseDto> expenses;
            
            if (role == "Employee")
            {
                // Employees only see their own expenses
                expenses = await _expenseService.GetExpensesAsync(
                    userId, categoryId, startDate, endDate, status);
            }
            else if (role == "Manager")
            {
                // Managers see their own expenses + their team's expenses
                expenses = await _expenseService.GetExpensesByManagerAsync(
                    userId, categoryId, startDate, endDate, status);
            }
            else // Finance
            {
                // Finance sees all expenses
                expenses = await _expenseService.GetExpensesAsync(
                    null, categoryId, startDate, endDate, status);
            }
                
            return Ok(expenses);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseResponseDto>> GetExpense(int id)
        {
            var expense = await _expenseService.GetExpenseByIdAsync(id);
            
            if (expense == null)
                return NotFound(new { message = "Expense not found" });
                
            var userId = GetUserId();
            var role = GetUserRole();
            
            // Employees can only view their own expenses
            if (role == "Employee" && expense.UserId != userId)
                return Forbid();
                
            return Ok(expense);
        }
        
        [HttpPost]
        public async Task<ActionResult<ExpenseResponseDto>> CreateExpense(CreateExpenseDto dto)
        {
            var userId = GetUserId();
            var expense = await _expenseService.CreateExpenseAsync(userId, dto);
            
            return CreatedAtAction(nameof(GetExpense), new { id = expense.ExpenseId }, expense);
        }

        [HttpPost("upload-receipt")]
        public async Task<ActionResult<object>> UploadReceipt([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded" });

            // Validate file type
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Invalid file type. Allowed types: PDF, JPG, PNG, GIF" });

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "File size exceeds 5MB limit" });

            try
            {
                // Create uploads directory if it doesn't exist
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "receipts");
                Directory.CreateDirectory(uploadsPath);

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return the relative URL
                var receiptUrl = $"/uploads/receipts/{fileName}";
                return Ok(new { receiptUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to upload file", error = ex.Message });
            }
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<ExpenseResponseDto>> UpdateExpense(int id, UpdateExpenseDto dto)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            
            var expense = await _expenseService.UpdateExpenseAsync(id, userId, role, dto);
            
            if (expense == null)
                return NotFound(new { message = "Expense not found or unauthorized" });
                
            return Ok(expense);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            
            var result = await _expenseService.DeleteExpenseAsync(id, userId, role);
            
            if (!result)
                return NotFound(new { message = "Expense not found or unauthorized" });
                
            return NoContent();
        }
        
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> UpdateExpenseStatus(int id, [FromBody] string status)
        {
            var validStatuses = new[] { "Pending", "Approved", "Rejected" };
            if (!validStatuses.Contains(status))
                return BadRequest(new { message = "Invalid status" });
                
            var result = await _expenseService.UpdateExpenseStatusAsync(id, status);
            
            if (!result)
                return NotFound(new { message = "Expense not found" });
                
            return NoContent();
        }
        
        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> ApproveExpense(int id, [FromBody] ApprovalDto? approvalDto)
        {
            var approverId = GetUserId();
            var notes = approvalDto?.Notes ?? string.Empty;
            
            var result = await _expenseService.ApproveExpenseAsync(id, approverId, notes);
            
            if (!result.Success)
                return NotFound(new { message = "Expense not found" });
            
            if (result.NeedsBudgetRequest)
            {
                return Ok(new 
                { 
                    message = "Expense approved but requires budget allocation", 
                    needsBudgetRequest = true,
                    budgetInfo = new
                    {
                        shortfallAmount = result.ShortfallAmount,
                        expenseAmount = result.ExpenseAmount,
                        expenseDescription = result.ExpenseDescription,
                        categoryName = result.CategoryName,
                        currentBudget = result.CurrentBudget,
                        currentUsed = result.CurrentUsed
                    }
                });
            }
                
            return Ok(new { message = "Expense approved successfully" });
        }
        
        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> RejectExpense(int id, [FromBody] ApprovalDto? approvalDto)
        {
            var approverId = GetUserId();
            var notes = approvalDto?.Notes ?? "Rejected";
            
            var result = await _expenseService.RejectExpenseAsync(id, approverId, notes);
            
            if (!result)
                return NotFound(new { message = "Expense not found" });
                
            return Ok(new { message = "Expense rejected successfully" });
        }
        
        [HttpPost("{id}/finalize-approval")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> FinalizeApproval(int id)
        {
            var financeUserId = GetUserId();
            
            var result = await _expenseService.FinalizeApprovalAsync(id, financeUserId);
            
            if (!result)
                return NotFound(new { message = "Expense not found or not in pending budget status" });
                
            return Ok(new { message = "Expense approved and budget allocated successfully" });
        }
        
        [HttpGet("pending")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetPendingExpenses()
        {
            var expenses = await _expenseService.GetExpensesAsync(null, null, null, null, "Pending");
            return Ok(expenses);
        }
        
        [HttpGet("dashboard")]
        public async Task<ActionResult<Dictionary<string, object>>> GetDashboardData()
        {
            var userId = GetUserId();
            var role = GetUserRole();
            
            var data = await _expenseService.GetDashboardDataAsync(userId, role);
            
            return Ok(data);
        }
    }
}
