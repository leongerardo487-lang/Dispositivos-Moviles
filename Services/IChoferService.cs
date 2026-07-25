/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Edgardo Cardona 17-07-26*/

using LoginMvcMariaDb.Models.Chofer;
using LoginMvcMariaDb.ViewModels;

namespace LoginMvcMariaDb.Services
{
    public interface IChoferService
    {
        Task<ChoferResultado> RegistrarAsync(RegistroChoferViewModel model);
        Task<SeguimientoResultado> IniciarSeguimientoAsync(SeguimientoChoferRequest request);
    }
}