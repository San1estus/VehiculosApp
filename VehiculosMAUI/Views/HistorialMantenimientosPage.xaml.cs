namespace VehiculosMAUI.Views;

public partial class HistorialMantenimientosPage : ContentPage
{
	public HistorialMantenimientosPage()
	{
      InitializeComponent();

		// Cargar datos de ejemplo o desde el backend
		LoadExampleData();
	}

	private void LoadExampleData()
	{
		var items = new List<string>
		{
			"10/03/2024 - Cambio de aceite - $500",
			"04/04/2024 - Rotación de llantas - $300"
		};

		collectionViewMantenimientos.ItemsSource = items;
	}
}