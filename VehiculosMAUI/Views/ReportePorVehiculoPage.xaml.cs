using VehiculosMAUI.Services.HttpServices;

namespace VehiculosMAUI.Views;

public partial class ReportePorVehiculoPage : ContentPage
{
	public ReportePorVehiculoPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		// Cargar vehículos para seleccionar
		try
		{
			var api = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(IApiService)) as IApiService;
			if (api == null)
				return;

          var lista = await api.GetAsync<List<DTOs.VehiculoDTO>>("vehiculo/fromdb");
			if (lista == null)
				return;

			pickerVehiculos.ItemsSource = lista.Select(v => new { v.Id, Display = $"{v.Placas} - {v.Marca?.Marca ?? "(sin marca)"}" }).ToList();
			pickerVehiculos.ItemDisplayBinding = new Binding("Display");
		}
		catch
		{
			// ignorar
		}
	}

	private async void VerReporte_Clicked(object sender, EventArgs e)
	{
		if (pickerVehiculos.SelectedItem is DTOs.VehiculoDTO v)
		{
			await DisplayAlert("Reporte", $"Reporte para {v.Placas}: (simulado)", "OK");
		}
		else
		{
			await DisplayAlert("Validación", "Seleccione un vehículo.", "OK");
		}
	}
}