using LoginMvcMariaDb.Services;
using LoginMvcMariaDb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers.Api
{
    [ApiController]
    [Route("api")]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthApiController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("auth/login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var resultado = await _authService.ValidarLoginAsync(request.UsuarioEmail, request.Password);
            return resultado.Exito ? Ok(resultado) : Unauthorized(resultado);
        }
    }
}