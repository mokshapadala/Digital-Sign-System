using DigitalSign.API.Data;
using DigitalSign.API.DTOs.Auth;
using DigitalSign.API.Helpers;
using DigitalSign.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DigitalSign.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Role
                })
                .ToList();

            return Ok(users);
        }
        

[Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var user = _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Mobile,
                    u.Company,
                    u.Designation,
                    u.City,
                    u.DateOfBirth,
                    u.Role
                })
                .FirstOrDefault();

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error fetching profile",
                error = ex.Message
            });
        }
    }
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
                return BadRequest("Passwords do not match");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            var user = await _context.Users.FindAsync(int.Parse(userId));

            if (user == null)
                return NotFound("User not found");

            if (!PasswordHelper.VerifyPassword(model.CurrentPassword?.Trim(), user.PasswordHash))
                return BadRequest("Current password is incorrect");

            user.PasswordHash = PasswordHelper.HashPassword(model.NewPassword);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Password changed successfully"
            });
        }
    }
}
