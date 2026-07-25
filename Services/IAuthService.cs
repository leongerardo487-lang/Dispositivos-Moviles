/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Edgardo Cardona 17-07-26*/

using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services
{
    public interface IAuthService
    {
        Task<LoginResultado> ValidarLoginAsync(string usuarioEmail, string password);
    }
}