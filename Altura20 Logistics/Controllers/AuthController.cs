using Altura20_Logistics.Contracts;
using Application.Interfaces.Security;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
            Console.WriteLine("Creando controller");

        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            Console.WriteLine("Logueando");
            try
            {
                var token = await _authService.LoginAsync(request.Username, request.Password);

                return Ok(new LoginResponse
                {
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> Test()
        {
            Console.WriteLine("Get ok");
            return Unauthorized();
        }
    }
}
