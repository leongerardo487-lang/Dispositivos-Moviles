namespace LoginMvcMariaDb.Models.Alumno
{
    public class TiempoEsperaResultado
    {
        public bool AutenticacionValida { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string? NombreParadaHabitual { get; set; }
        public string? HorarioTeoricoProgramado { get; set; }
        public int? MinutosEsperaEstimado { get; set; }
        public bool AutobusEnMovimiento { get; set; }
    }
}