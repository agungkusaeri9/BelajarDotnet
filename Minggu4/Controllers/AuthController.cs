using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minggu4.Data;
using Minggu4.Entities;
using Minggu4.Services;

namespace Minggu4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {   
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<string> _passwordHasher;
        private readonly JwtService _jwtService;
        public AuthController(AppDbContext appDbContext, IPasswordHasher<string> passwordHasher, JwtService jwtService)
        {
            _context = appDbContext;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            try
            {
                var user = await _context.Users.FirstAsync(u => u.Username == request.Username);
                if (user == null)
                {
                    return NotFound(new {Message="User tidak ditemukan"});
                }
              
                var checkPassword = _passwordHasher.VerifyHashedPassword(user.Username, user.Password, request.Password);

                if(checkPassword != PasswordVerificationResult.Success)
                {
                    return BadRequest(new
                    {
                        Message = "Password salah"
                    });
                }


                var userToken = _jwtService.GenerateToken(user.Username, user.Role);

                return Ok(new
                {
                    Message = "Login berhasil",
                    Data = new
                    {
                        User = user,
                        Token  = userToken
                    }
                });


            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            if(registerDTO.Password != registerDTO.PasswordConfirmation)
            {
                return BadRequest(new {Message="Password dan Password Confirmation tidak sama"});
            }
                
            var cekUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == registerDTO.Username);
            if (cekUser != null) {
                return BadRequest(new
                {
                    Message = "Username sudah ada di database"
                });
             }

            try
            {
                var newUser = new User
                {
                    Name = registerDTO.Name,
                    Username = registerDTO.Username,
                    Role = "admin"
                };

                newUser.Password = _passwordHasher.HashPassword(registerDTO.Username, registerDTO.Password);

                _context.Add(newUser);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "User berhasil register",
                    Data = newUser
                });
            }catch(Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        [Authorize(Roles ="admin")]
        [HttpGet("admin")]
        public IActionResult GetProfile()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Message = "Profile berhasil diambil",
                Username = username,
                Role = role
            });
        }

        [Authorize(Roles = "operator")]
        [HttpGet("operator")]
        public IActionResult You()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Message = "Profile berhasil diambil",
                Username = username,
                Role = role
            });
        }



        public class LoginDto()
        {

            [Required(ErrorMessage = "Username tidak boleh kosong")]
            public string Username { get; set; } = string.Empty;
            [Required(ErrorMessage = "Password tidak boleh kosong")]

            public string Password { get; set; } = string.Empty;
        }

        public class RegisterDTO()
        {

            [Required(ErrorMessage = "Name tidak boleh kosong")]
            public string Name { get; set; } = string.Empty;
            [Required(ErrorMessage = "Name tidak boleh kosong")]
            public string Username { get; set; } = string.Empty;
            [Required(ErrorMessage = "Password tidak boleh kosong")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password Confirmation tidak boleh kosong")]
            public string PasswordConfirmation { get; set; } = string.Empty;
        }

    }





}
