/* Autor: Oscar Jimenez
   Empresa: Unimex
   Fecha: 22-07-26
   Marca Cambio: Oscar Jimenez 22-07-26*/

using Microsoft.Extensions.DependencyInjection;

namespace UmverSchoolApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}