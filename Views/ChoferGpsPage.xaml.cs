/* Autor: Oscar Jimenez 
   Empresa: Unimex
   Fecha: 23-07-26
   Marca Cambio: Oscar Jimenez 23-07-26
                 Edgardo Cardona 24-07-26*/

using Microsoft.Maui.Devices.Sensors;
using UmverSchoolApp.Models;
using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class ChoferGpsPage : ContentPage
{
    private readonly ApiService _api;
    private IDispatcherTimer? _timer;
    private int _idChofer;
    private int _idRuta = 1; // en un flujo real viene del login/validación del chofer

    public ChoferGpsPage(ApiService api, int idChofer)
    {
        InitializeComponent();
        _api = api;
        _idChofer = idChofer;
    }

    private async void OnActivarGpsClicked(object? sender, EventArgs e)
    {
        var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (permiso != PermissionStatus.Granted)
        {
            LabelEstado.Text = "Permiso de ubicación denegado.";
            return;
        }

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(8);
        _timer.Tick += async (_, __) => await EnviarUbicacionAsync();
        _timer.Start();

        await EnviarUbicacionAsync();
    }

    private async Task EnviarUbicacionAsync()
    {
        var ubicacion = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));
        if (ubicacion is null) return;

        var resultado = await _api.IniciarSeguimientoAsync(new SeguimientoChoferRequest
        {
            IdConductor = _idChofer,
            IdRutaAsignada = _idRuta,
            LatitudInicial = (decimal)ubicacion.Latitude,
            LongitudInicial = (decimal)ubicacion.Longitude,
            PermisoGpsActivo = true
        });

        LabelEstado.Text = resultado?.Mensaje ?? "Sin respuesta del servidor";

        // Mueve el marcador en el mapa HTML
        await MapaWebView.EvaluateJavaScriptAsync(
            $"actualizarPosicion({ubicacion.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
            $"{ubicacion.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)})");
    }
}