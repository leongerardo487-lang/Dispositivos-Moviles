using LoginMvcMariaDb.Services;
using LoginMvcMariaDb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers.Api
{
    [ApiController]
    [Route("api")]
    public class AlumnoApiController : ControllerBase
    {
        private readonly IAlumnoService _alumnoService;

        public AlumnoApiController(IAlumnoService alumnoService)
        {
            _alumnoService = alumnoService;
        }

        // POST api/alumno/registro
        [HttpPost("alumno/registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroAlumnoViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var resultado = await _alumnoService.RegistrarAsync(model);
            return resultado.Exito ? Ok(resultado) : Conflict(resultado);
        }

        // Ficha 2 pide: EndPoint "api/Tiempo de horario", Metodo "Http get, post"
        [HttpGet("tiempodehorario")]
        [HttpPost("tiempodehorario")]
        public async Task<IActionResult> TiempoDeHorario([FromQuery] int? id_alumno, [FromBody] int? idAlumnoBody)
        {
            var idAlumno = id_alumno ?? idAlumnoBody;
            if (idAlumno is null) return BadRequest(new { mensaje = "id_alumno es obligatorio" });

            var resultado = await _alumnoService.ConsultarTiempoEsperaAsync(idAlumno.Value);
            return resultado.AutenticacionValida ? Ok(resultado) : BadRequest(resultado);
        }

        // Ficha 3 pide: EndPoint "post/api/llegada destino", Método "post"
[HttpPost("llegadadestino")]
public async Task<IActionResult> LlegadaDestino([FromBody] IdUnidadTransporteRequest request)
{
    var resultado = await _alumnoService.ConsultarLlegadaDestinoAsync(request.IdUnidadTransporte);
    return Ok(resultado);
}

// Complemento: para dibujar en el mapa las paradas restantes + destino
[HttpGet("rutas/{idRuta}/paradas")]
public async Task<IActionResult> ParadasDeRuta(int idRuta)
{
    var paradas = await _alumnoService.ConsultarParadasRutaAsync(idRuta);
    return Ok(paradas);
}
    }
}