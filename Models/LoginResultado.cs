/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 15-07-26
   Marca Cambio: Edgardo Cardona 15-07-26
                 Javier Garcia 15-07-26
                 Owen Rios 15-07-26
                 Gerardo Leon 15-07-26
                 Oscar Jimenez 15-07-26*/

namespace LoginMvcMariaDb.Models
{
    public class LoginResultado
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdUsuario { get; set; }
        public string? Usuario { get; set; }
        public string? Email { get; set; }
        public string? Nombre { get; set; }
        public string? Rol { get; set; }
        public int? IdChofer { get; set; }
        public int? IdAlumno { get; set; }
    }
}