using Microsoft.AspNetCore.Http;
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
                var result = new
                {
                    Name = request.Name,
                    Username = request.UserName,
                    Email = request.Email,
                };

                _logger.LogWarning("Create user: {Result}", result);
                //_logger.LogInformation("Create user:", result);

                return Ok(result);
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
