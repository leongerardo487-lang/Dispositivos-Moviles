/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 24-07-26
   Marca Cambio: Edgardo Cardona 24-07-26
                 Javier Garcia 24-07-26
                 Owen Rios 24-07-26
                 Gerardo Leon 24-07-26
                 Oscar Jimenez 22-07-26*/


using System.Net.Http.Json;
using UmverSchoolApp.Models;

namespace UmverSchoolApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        // Emulador Android -> 10.0.2.2 ; dispositivo físico -> IP local de tu PC
        private const string BaseUrl = "http://10.12.189.46:5235/api/";

        public ApiService()
        {
            _http = new HttpClient { BaseAddress = new Uri(BaseUrl) };
        }

        public async Task<LoginResultado?> LoginAsync(string usuarioEmail, string password)
{
    var resp = await _http.PostAsJsonAsync("auth/login", new { usuarioEmail, password });
    return await resp.Content.ReadFromJsonAsync<LoginResultado>();
}

        public async Task<bool> RegistrarChoferAsync(RegistroChoferRequest req)
        {
            var resp = await _http.PostAsJsonAsync("chofer/registro", req);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> RegistrarAlumnoAsync(RegistroAlumnoRequest req)
        {
            var resp = await _http.PostAsJsonAsync("alumno/registro", req);
            return resp.IsSuccessStatusCode;
        }

        public async Task<SeguimientoResultado?> IniciarSeguimientoAsync(SeguimientoChoferRequest req)
        {
            var resp = await _http.PostAsJsonAsync("seguimientochofer", req);
            return await resp.Content.ReadFromJsonAsync<SeguimientoResultado>();
        }

        public async Task<TiempoEsperaResultado?> ConsultarTiempoEsperaAsync(int idAlumno)
        {
            var resp = await _http.GetAsync($"tiempodehorario?id_alumno={idAlumno}");
            return await resp.Content.ReadFromJsonAsync<TiempoEsperaResultado>();
        }

        public async Task<LlegadaDestinoResultado?> ConsultarLlegadaDestinoAsync(int idUnidadTransporte)
        {
            var resp = await _http.PostAsJsonAsync("llegadadestino", new { id_unidad_transporte = idUnidadTransporte });
            return await resp.Content.ReadFromJsonAsync<LlegadaDestinoResultado>();
        }

        public async Task<List<ParadaRutaDto>?> ConsultarParadasAsync(int idRuta)
        {
            var resp = await _http.GetAsync($"rutas/{idRuta}/paradas");
            return await resp.Content.ReadFromJsonAsync<List<ParadaRutaDto>>();
        }
    }
}