namespace LoginMvcMariaDb.Models.Chofer
{
    public class SeguimientoResultado
    {
        public string EstatusRegistro { get; set; } = string.Empty; // EXITOSO | ERROR
        public string Mensaje { get; set; } = string.Empty;
        public string? HoraActivacion { get; set; }
        public bool TransmitiendoEnVivo { get; set; }
    }
}