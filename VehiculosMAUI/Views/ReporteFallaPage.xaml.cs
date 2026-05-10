namespace VehiculosMAUI.Views;

public partial class ReporteFallaPage : ContentPage
{
	public ReporteFallaPage()
	{
		InitializeComponent();
        btnGuardarReporte.Clicked += BtnGuardarReporte_Clicked;
	}

	private async void BtnGuardarReporte_Clicked(object sender, EventArgs e)
	{
		var descripcion = txtDescripcion.Text;
		var fecha = datePickerReporte.Date;
		if (string.IsNullOrWhiteSpace(descripcion))
		{
			await DisplayAlert("Validación", "Ingrese la descripción del problema.", "OK");
			return;
		}

		// Simulación de guardado
		await DisplayAlert("Reporte", "Reporte guardado (simulado).", "OK");
		await Navigation.PopAsync();
	}
}