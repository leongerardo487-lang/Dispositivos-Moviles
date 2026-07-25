using LoginMvcMariaDb.Services;
using LoginMvcMariaDb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers.Api
{
    [ApiController]
    [Route("api")]
    public class ChoferApiController : ControllerBase
    {
        private readonly IChoferService _choferService;

        public ChoferApiController(IChoferService choferService)
        {
            _choferService = choferService;
        }

        // POST api/chofer/registro
        [HttpPost("chofer/registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroChoferViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var resultado = await _choferService.RegistrarAsync(model);
            return resultado.Exito ? Ok(resultado) : Conflict(resultado);
        }

        // GET/POST api/seguimientochofer
        [HttpPost("seguimientochofer")]
        [HttpGet("seguimientochofer")]
        public async Task<IActionResult> SeguimientoChofer([FromBody] SeguimientoChoferRequest? request)
        {
            // Soporta también GET con querystring para pruebas rápidas desde el navegador
            if (request is null && Request.Method == "GET")
            {
                if (!int.TryParse(Request.Query["id_conductor"], out var idConductor) ||
                    !int.TryParse(Request.Query["id_ruta_asignada"], out var idRuta) ||
                    !decimal.TryParse(Request.Query["latitud_inicial"], out var lat) ||
                    !decimal.TryParse(Request.Query["longitud_inicial"], out var lon) ||
                    !bool.TryParse(Request.Query["permiso_gps_activo"], out var permisoGps))
                {
                    return BadRequest(new { mensaje = "Faltan parámetros o tienen formato inválido en el querystring." });
                }

                request = new SeguimientoChoferRequest
                {
                    IdConductor = idConductor,
                    IdRutaAsignada = idRuta,
                    LatitudInicial = lat,
                    LongitudInicial = lon,
                    PermisoGpsActivo = permisoGps
                };
            }

            if (request is null)
            {
                return BadRequest(new { mensaje = "Cuerpo de la petición vacío." });
            }

            var resultado = await _choferService.IniciarSeguimientoAsync(request);
            return resultado.EstatusRegistro == "EXITOSO" ? Ok(resultado) : BadRequest(resultado);
        }
    }
}