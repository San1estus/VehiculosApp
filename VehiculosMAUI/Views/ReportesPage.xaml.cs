namespace VehiculosMAUI.Views;

public partial class ReportesPage : ContentPage
{
	public ReportesPage()
	{
		InitializeComponent();
	}

	private async void HistorialPorVehiculo_Clicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ReportePorVehiculoPage));
	}

	private async void GastosPorVehiculo_Clicked(object sender, EventArgs e)
	{
		await DisplayAlert("Gastos", "Funcionalidad simulada: mostrar gastos por vehículo.", "OK");
	}

	private async void MasIncidencias_Clicked(object sender, EventArgs e)
	{
		await DisplayAlert("Incidencias", "Funcionalidad simulada: mostrar vehículos con más incidencias.", "OK");
	}
}