namespace LoginMvcMariaDb.Models.Alumno
{
    public class LlegadaDestinoResultado
    {
        public string? DestinoCampus { get; set; }
        public decimal? DistanciaRestanteKilometros { get; set; }
        public string? HoraEstimadaArribo { get; set; }
        public string? EstadoPuntualidad { get; set; }
        public string? TraficoDetectado { get; set; }
    }
}