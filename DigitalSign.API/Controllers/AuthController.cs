using DigitalSign.API.Data;
using DigitalSign.API.DTOs.Auth;
using DigitalSign.API.Helpers;
using DigitalSign.API.Models;
using DigitalSign.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DigitalSign.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // ================= REGISTER =================
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage);

                    return BadRequest(errors);
                }

                if (_context.Users.Any(u => u.Email == dto.Email))
                    return BadRequest("User already exists");

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Role = dto.Role,
                    PasswordHash = PasswordHelper.HashPassword(dto.Password),
                    Mobile = dto.Mobile,
                    Company = dto.Company,
                    Designation = dto.Designation,
                    City = dto.City,
                    DateOfBirth = dto.DateOfBirth
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok(new
                {
                    message = "User registered successfully"
                });
            }
            catch (Exception ex)
            {
                // In real-world → log this
                return StatusCode(500, new
                {
                    message = "Something went wrong during registration",
                    error = ex.Message
                });
            }
        }

        // ================= LOGIN =================
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {   
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage);

                    return BadRequest(errors);
                }

                var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);

                if (user == null)
                    return Unauthorized("Invalid email");

                if (!PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
                    return Unauthorized("Invalid password");

                var token = _tokenService.CreateToken(user);

                return Ok(new
                {
                    token = token,
                    role = user.Role
                });
            }
            catch (Exception ex)
            {
                // In production → log using ILogger
                return StatusCode(500, new
                {
                    message = "Something went wrong during login",
                    error = ex.Message
                });
            }
        }
        
    }
}