/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 24-07-26
   Marca Cambio: Edgardo Cardona 24-07-26
                 Javier Garcia 24-07-26
                 Owen Rios 24-07-26
                 Gerardo Leon 24-07-26
                 Oscar Jimenez 22-07-26*/



namespace UmverSchoolApp.Models
{

public class RegistroAlumnoRequest
{
    public string Usuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public string NombreTutor { get; set; } = string.Empty;
}

    public class TiempoEsperaResultado
    {
        public bool AutenticacionValida { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string? NombreParadaHabitual { get; set; }
        public string? HorarioTeoricoProgramado { get; set; }
        public int? MinutosEsperaEstimado { get; set; }
        public bool AutobusEnMovimiento { get; set; }
    }

    public class LlegadaDestinoResultado
    {
        public string? DestinoCampus { get; set; }
        public decimal? DistanciaRestanteKilometros { get; set; }
        public string? HoraEstimadaArribo { get; set; }
        public string? EstadoPuntualidad { get; set; }
        public string? TraficoDetectado { get; set; }
    }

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