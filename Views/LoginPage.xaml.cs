/* Autor: Javier Garcia
   Empresa: Unimex
   Fecha: 20-07-26
   Marca Cambio: Javier Garcia 20-07-26
                 Owen Garcia 20-07-26*/

using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api;

    public LoginPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnEntrarClicked(object? sender, EventArgs e)
    {
        try
        {
            var resultado = await _api.LoginAsync(EntryUsuario.Text, EntryPassword.Text);
            if (resultado is null || !resultado.Exito || resultado.IdUsuario is null)
            {
                LabelError.Text = resultado?.Mensaje ?? "No se pudo conectar con el servidor.";
                return;
            }

            if (PickerRol.SelectedItem?.ToString() == "Chofer")
            {
                if (resultado.IdChofer is null)
                {
                    LabelError.Text = "Este usuario no tiene perfil de chofer.";
                    return;
                }
                await Navigation.PushAsync(new ChoferGpsPage(_api, resultado.IdChofer.Value));
            }
            else
            {
                if (resultado.IdAlumno is null)
                {
                    LabelError.Text = "Este usuario no tiene perfil de alumno.";
                    return;
                }
                await Navigation.PushAsync(new AlumnoEsperaPage(_api, resultado.IdAlumno.Value));
            }
        }
        catch (Exception ex)
        {
            LabelError.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnRegistroChoferClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new ChoferRegistroPage(_api));

    private async void OnRegistroAlumnoClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new AlumnoRegistroPage(_api));
}