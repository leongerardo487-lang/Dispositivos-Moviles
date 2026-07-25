using System.ComponentModel.DataAnnotations;

namespace LoginMvcMariaDb.ViewModels
{
    public class RegistroAlumnoViewModel
    {
        [Required] public string Usuario { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        [Required] public string Nombre { get; set; } = string.Empty;
        [Required] public string Matricula { get; set; } = string.Empty;
        public string? NombreTutor { get; set; }
    }
}