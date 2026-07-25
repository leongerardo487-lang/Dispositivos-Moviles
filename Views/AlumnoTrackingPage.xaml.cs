/* Autor: Gerardo Leon
   Empresa: Unimex
   Fecha: 22-07-26
   Marca Cambio: Gerardo Leon 22-07-26
                 Oscar Jimenez 23-07-26*/

using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class AlumnoTrackingPage : ContentPage
{
    private readonly ApiService _api;
    private IDispatcherTimer? _timer;
    private int _idUnidadTransporte = 1; // viene de la ruta asignada al alumno

    public AlumnoTrackingPage(ApiService api) { InitializeComponent(); _api = api; }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // dibuja las paradas restantes y el destino una sola vez
        var paradas = await _api.ConsultarParadasAsync(idRuta: 1);
        if (paradas is not null)
        {
            foreach (var p in paradas)
            {
                await MapaWebView.EvaluateJavaScriptAsync(
                    $"agregarParada({p.Latitud.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                    $"{p.Longitud.ToString(System.Globalization.CultureInfo.InvariantCulture)}, '{p.NombreParada}')");
            }
        }

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(10);
        _timer.Tick += async (_, __) => await ActualizarLlegadaAsync();
        _timer.Start();
        await ActualizarLlegadaAsync();
    }

    private async Task ActualizarLlegadaAsync()
    {
        var resultado = await _api.ConsultarLlegadaDestinoAsync(_idUnidadTransporte);
        if (resultado is null) return;

        LabelInfo.Text = $"Destino: {resultado.DestinoCampus}";
        LabelDetalle.Text = $"{resultado.DistanciaRestanteKilometros} km restantes · " +
                             $"Llegada estimada {resultado.HoraEstimadaArribo} · " +
                             $"{resultado.EstadoPuntualidad} · Tráfico: {resultado.TraficoDetectado}";
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
    }
}