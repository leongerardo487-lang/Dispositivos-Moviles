using System.Text.Json.Serialization;

namespace LoginMvcMariaDb.ViewModels
{
    public class SeguimientoChoferRequest
    {
        [JsonPropertyName("id_conductor")]
        public int IdConductor { get; set; }

        [JsonPropertyName("id_ruta_asignada")]
        public int IdRutaAsignada { get; set; }

        [JsonPropertyName("latitud_inicial")]
        public decimal LatitudInicial { get; set; }

        [JsonPropertyName("longitud_inicial")]
        public decimal LongitudInicial { get; set; }

        [JsonPropertyName("permiso_gps_activo")]
        public bool PermisoGpsActivo { get; set; }
    }
}