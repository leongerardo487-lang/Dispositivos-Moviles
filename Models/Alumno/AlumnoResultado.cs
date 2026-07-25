namespace LoginMvcMariaDb.Models.Alumno
{
    public class AlumnoResultado
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdAlumno { get; set; }
    }
}