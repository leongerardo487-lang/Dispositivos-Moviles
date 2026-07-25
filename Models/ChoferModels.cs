/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 24-07-26
   Marca Cambio: Edgardo Cardona 24-07-26
                 Javier Garcia 24-07-26
                 Owen Rios 24-07-26
                 Gerardo Leon 24-07-26
                 Oscar Jimenez 22-07-26*/

using System.Text.Json.Serialization;

namespace UmverSchoolApp.Models
{
    public class RegistroChoferRequest
    {
        public string Usuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string NumeroLicencia { get; set; } = string.Empty;
        public string PlacaUnidad { get; set; } = string.Empty;
    }

    public class SeguimientoChoferRequest
    {
        [JsonPropertyName("id_conductor")] public int IdConductor { get; set; }
        [JsonPropertyName("id_ruta_asignada")] public int IdRutaAsignada { get; set; }
        [JsonPropertyName("latitud_inicial")] public decimal LatitudInicial { get; set; }
        [JsonPropertyName("longitud_inicial")] public decimal LongitudInicial { get; set; }
        [JsonPropertyName("permiso_gps_activo")] public bool PermisoGpsActivo { get; set; }
    }

    public class SeguimientoResultado
    {
        public string EstatusRegistro { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public string? HoraActivacion { get; set; }
        public bool TransmitiendoEnVivo { get; set; }
    }
}