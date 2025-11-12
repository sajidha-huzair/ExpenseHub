using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;
using System.Security.Claims;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var user = await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.Role,
                    u.MonthlyBudget,
                    u.CreatedAt
                })
                .FirstOrDefaultAsync();
                
            if (user == null)
                return NotFound();
                
            return Ok(user);
        }
        
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();
                
            user.Name = dto.Name ?? user.Name;
            
            // Finance can set their own budget (represents total org budget)
            // Employees can set their own budget (independent, self-managed)
            // Managers have budgets allocated by Finance (cannot self-edit)
            if ((user.Role == "Employee" || user.Role == "Finance") && dto.MonthlyBudget.HasValue)
            {
                user.MonthlyBudget = dto.MonthlyBudget.Value;
            }
            
            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Profile updated successfully" });
        }
        
        [HttpGet("all")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> GetAllUsers()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            IQueryable<User> query = _context.Users;
            
            // Managers only see their assigned employees
            if (role == "Manager")
            {
                query = query.Where(u => u.ManagerId == currentUserId && u.Role == "Employee");
            }
            // Finance sees all users
            
            var users = await query
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.Role,
                    u.ManagerId,
                    u.MonthlyBudget,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();
                
            return Ok(users);
        }
        
        [HttpPut("{userId}/status")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> ToggleUserStatus(int userId, [FromBody] ToggleStatusDto dto)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Managers can only toggle status of their assigned employees
            if (role == "Manager")
            {
                if (user.ManagerId != currentUserId || user.Role != "Employee")
                    return Forbid();
            }
            // Finance can toggle any user
                
            user.IsActive = dto.IsActive;
            await _context.SaveChangesAsync();
            
            return Ok(new { message = $"User {(dto.IsActive ? "activated" : "deactivated")} successfully" });
        }
        
        [HttpPut("{userId}/assign-manager")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> AssignManager(int userId, [FromBody] AssignManagerDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });
                
            if (user.Role != "Employee")
                return BadRequest(new { message = "Only employees can be assigned to managers" });
                
            // Validate manager exists and is a Manager
            if (dto.ManagerId.HasValue)
            {
                var manager = await _context.Users.FindAsync(dto.ManagerId.Value);
                if (manager == null || manager.Role != "Manager")
                    return BadRequest(new { message = "Invalid manager" });
            }
                
            user.ManagerId = dto.ManagerId;
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Manager assigned successfully" });
        }
        
        [HttpGet("employees")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> GetEmployees()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
            
            IQueryable<User> query = _context.Users.Where(u => u.Role == "Employee" && u.IsActive);
            
            // Managers only see their assigned employees
            if (role == "Manager")
            {
                query = query.Where(u => u.ManagerId == currentUserId);
            }
            // Finance sees all employees
            
            var employees = await query
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.ManagerId,
                    ManagerName = u.ManagerId.HasValue 
                        ? _context.Users.Where(m => m.UserId == u.ManagerId).Select(m => m.Name).FirstOrDefault()
                        : null
                })
                .ToListAsync();
                
            return Ok(employees);
        }
        
        [HttpGet("managers")]
        [Authorize(Roles = "Manager,Finance")]
        public async Task<IActionResult> GetManagers()
        {
            var managers = await _context.Users
                .Where(u => u.Role == "Manager" && u.IsActive)
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    TeamCount = _context.Users.Count(emp => emp.ManagerId == u.UserId && emp.IsActive)
                })
                .ToListAsync();
                
            return Ok(managers);
        }
        
        [HttpPut("budget")]
        public async Task<IActionResult> UpdateMyBudget([FromBody] UpdateBudgetDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Employees can always set their own budget
            // Managers and Finance need to check if Finance-managed
            if (user.Role != "Employee" && user.IsFinanceManaged)
                return BadRequest(new { message = "Your budget is managed by Finance. Please contact Finance to update it." });
            
            user.MonthlyBudget = dto.MonthlyBudget;
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Budget updated successfully", monthlyBudget = user.MonthlyBudget });
        }
        
        [HttpPut("{userId}/budget")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> UpdateUserBudget(int userId, [FromBody] UpdateBudgetDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Finance can set budgets for Managers and Finance users
            // Employees set their own budgets
            if (user.Role == "Employee")
                return BadRequest(new { message = "Employees manage their own budgets" });
            
            // If updating a Manager's budget, check against Finance's total budget
            if (user.Role == "Manager")
            {
                // Get Finance user's budget (organizational total)
                var financeUser = await _context.Users
                    .Where(u => u.Role == "Finance")
                    .FirstOrDefaultAsync();
                
                if (financeUser == null)
                    return BadRequest(new { message = "Finance user not found in system" });
                
                // Single manager budget cannot exceed total org budget
                if (dto.MonthlyBudget > financeUser.MonthlyBudget)
                {
                    return BadRequest(new { 
                        message = $"Manager budget (${dto.MonthlyBudget:N2}) cannot exceed organizational budget (${financeUser.MonthlyBudget:N2})" 
                    });
                }
                
                // Calculate sum of all other managers' budgets
                var otherManagersBudgetSum = await _context.Users
                    .Where(u => u.Role == "Manager" && u.UserId != userId)
                    .SumAsync(u => u.MonthlyBudget);
                
                // Check if total allocation would exceed org budget
                var totalAllocated = otherManagersBudgetSum + dto.MonthlyBudget;
                
                if (totalAllocated > financeUser.MonthlyBudget)
                {
                    var available = financeUser.MonthlyBudget - otherManagersBudgetSum;
                    return BadRequest(new { 
                        message = $"Total manager budgets (${totalAllocated:N2}) would exceed organizational budget (${financeUser.MonthlyBudget:N2}). Available to allocate: ${available:N2}" 
                    });
                }
            }
            
            user.MonthlyBudget = dto.MonthlyBudget;
            user.IsFinanceManaged = true; // Mark as Finance-managed
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Budget updated successfully" });
        }
    }
    
    public class UpdateProfileDto
    {
        public string? Name { get; set; }
        public string? Password { get; set; }
        public decimal? MonthlyBudget { get; set; }
    }
    
    public class AssignManagerDto
    {
        public int? ManagerId { get; set; }
    }
    
    public class UpdateBudgetDto
    {
        public decimal MonthlyBudget { get; set; }
    }
    
    public class ToggleStatusDto
    {
        public bool IsActive { get; set; }
    }
}
