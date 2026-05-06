using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SEM2WebAPI.Dtos.Request;
using SEM2WebAPI.Services.Interfaces;

namespace SEM2WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService): ControllerBase
   
    {
        [HttpPost("register/student")]
        public void RegisterStudent(RegisterStudentDto registerStudentDto)
        {

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto) // from login dto, This method will handle user login and return a JWT token if the credentials are valid
        {
            var loginResponse = await authService.LoginAsync(loginDto);
            return loginResponse.Success ? Ok(loginResponse) : Unauthorized(loginResponse);
        }
    }
}
