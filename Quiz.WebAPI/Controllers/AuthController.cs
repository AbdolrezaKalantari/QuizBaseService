using Microsoft.AspNetCore.Mvc;
using Quiz.Application.DTOs;
using Quiz.Infrastructure.Persistence;
using Quiz.Infrastructure.Persistence.Identity;
using QuizService.Domain.Entities;

namespace Quiz.WebAPI.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly QuizDbContext _context;
        private readonly JwtTokenService _tokenService;

        public AuthController(QuizDbContext context, JwtTokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRequestDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Role = "user"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _tokenService.GeneratedToken(user);
            return Ok(new AuthResponseDto { Token = token, Email = user.Email, Role = user.Role });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] AuthRequestDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = _tokenService.GeneratedToken(user);
            return Ok(new AuthResponseDto { Token = token, Email = user.Email, Role = user.Role });
        }
    }
}
