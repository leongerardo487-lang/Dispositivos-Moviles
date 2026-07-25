using System.Text.Json.Serialization;

namespace LoginMvcMariaDb.ViewModels
{
    public class IdUnidadTransporteRequest
    {
        [JsonPropertyName("id_unidad_transporte")]
        public int IdUnidadTransporte { get; set; }
    }
}