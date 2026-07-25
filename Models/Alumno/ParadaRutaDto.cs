namespace LoginMvcMariaDb.Models.Alumno
{
    public class ParadaRutaDto
    {
        public int IdParada { get; set; }
        public string NombreParada { get; set; } = string.Empty;
        public int Orden { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string HorarioTeorico { get; set; } = string.Empty;
    }
}