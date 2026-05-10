namespace VehiculosMAUI.Views;

public partial class RegistrarMantenimientoPage : ContentPage
{
	public RegistrarMantenimientoPage()
	{
      InitializeComponent();

		// Inicializar picker de tipos
		pickerTipoServicio.ItemsSource = new List<string> { "Cambio de aceite", "Rotación de llantas", "Frenos" };

		// Manejo del botón Guardar si existe
		btnGuardar.Clicked += BtnGuardar_Clicked;
	}

	private async void BtnGuardar_Clicked(object sender, EventArgs e)
	{
		await DisplayAlert("Guardar", "Mantenimiento guardado (simulado).", "OK");
		await Navigation.PopAsync();
	}
}