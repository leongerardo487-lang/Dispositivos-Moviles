/* Autor: Javier Garcia
   Empresa: Unimex
   Fecha: 20-07-26
   Marca Cambio: Javier Garcia 20-07-26
                 Owen Rios 21-07-26*/

using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class AlumnoEsperaPage : ContentPage
{
    private readonly ApiService _api;
    private int _idAlumno;

    public AlumnoEsperaPage(ApiService api, int idAlumno)
    {
        InitializeComponent();
        _api = api;
        _idAlumno = idAlumno;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var resultado = await _api.ConsultarTiempoEsperaAsync(_idAlumno);
        if (resultado is null || !resultado.AutenticacionValida)
        {
            LabelParada.Text = resultado?.Mensaje ?? "No se pudo consultar el estado.";
            return;
        }

        LabelParada.Text = resultado.NombreParadaHabitual;
        LabelHorario.Text = $"Horario programado: {resultado.HorarioTeoricoProgramado}";
        LabelEspera.Text = $"{resultado.MinutosEsperaEstimado} min";
        LabelMovimiento.Text = resultado.AutobusEnMovimiento ? "🟢 Transporte en movimiento" : "⚪ Transporte sin iniciar ruta";
    }

    private async void OnSubiAlTransporteClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new AlumnoTrackingPage(_api));
}