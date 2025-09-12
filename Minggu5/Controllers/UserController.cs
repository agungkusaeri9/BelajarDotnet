using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Minggu5.Validators.User;
using Serilog;

namespace Minggu5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDTO request)
        {
            try
            {
                // sengaja bikin error runtime
                //throw new Exception("Simulasi error saat create user");

                var result = new
                {
                    Name = request.Name,
                    Username = request.UserName,
                    Email = request.Email,
                };

                _logger.LogInformation("✅ User created successfully: {UserId}", 123);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error : {Ex}", ex.Message);
                return BadRequest(new { Status = false, Message = ex.Message });
            }
        }

    }
}
