using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;
using ExpenseManagementAPI.Models.DTOs;
using ExpenseManagementAPI.Services;
using BCrypt.Net;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;
        
        public AuthController(ApplicationDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }
        
        [HttpPost("register")]
        public async Task<ActionResult<object>> Register(RegisterDto dto)
        {
            // Check if user already exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return BadRequest(new { message = "Email already registered" });
            }
            
            // Validate role
            var validRoles = new[] { "Manager", "Employee", "Finance" };
            if (!validRoles.Contains(dto.Role))
            {
                return BadRequest(new { message = "Invalid role" });
            }
            
            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role,
                MonthlyBudget = dto.MonthlyBudget
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            var token = _tokenService.GenerateToken(user.UserId, user.Email, user.Role, user.Name);
            
            return Ok(new
            {
                token,
                user = new
                {
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Role,
                    monthlyBudget = user.MonthlyBudget
                }
            });
        }
        
        [HttpPost("login")]
        public async Task<ActionResult<object>> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }
            
            if (!user.IsActive)
            {
                return Unauthorized(new { message = "Account is inactive" });
            }
            
            var token = _tokenService.GenerateToken(user.UserId, user.Email, user.Role, user.Name);
            
            return Ok(new
            {
                token,
                user = new
                {
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Role,
                    monthlyBudget = user.MonthlyBudget
                }
            });
        }
    }
}
