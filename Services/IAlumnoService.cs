/* Autor: Gerardo Leon
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Gerardo Leon 17-07-26*/

using LoginMvcMariaDb.Models.Alumno;
using LoginMvcMariaDb.ViewModels;

namespace LoginMvcMariaDb.Services
{
    public interface IAlumnoService
    {
        Task<AlumnoResultado> RegistrarAsync(RegistroAlumnoViewModel model);
        Task<TiempoEsperaResultado> ConsultarTiempoEsperaAsync(int idAlumno);

        // En IAlumnoService.cs, dentro de la interfaz:
        Task<LlegadaDestinoResultado> ConsultarLlegadaDestinoAsync(int idUnidadTransporte);
        Task<List<ParadaRutaDto>> ConsultarParadasRutaAsync(int idRuta);
    }
    
}