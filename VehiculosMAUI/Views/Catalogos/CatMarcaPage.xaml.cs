using VehiculosMAUI.DTOs;
using VehiculosMAUI.Services.HttpServices;

namespace VehiculosMAUI.Views.Catalogos;

public partial class CatMarcaPage : ContentPage
{
    private readonly IApiService apiService;

    public CatMarcaPage(IApiService apiService)
	{
		InitializeComponent();
        this.apiService = apiService;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        var crearCatMarcaDTO = new CrearCatMarcaDTO
        {
            Marca = txtMarca.Text
        };
        if (string.IsNullOrWhiteSpace(crearCatMarcaDTO.Marca))
        {
            await DisplayAlert("Validación", "Ingrese el nombre de la marca.", "OK");
            return;
        }

        try
        {
            var response = await apiService.PostAsync<CrearCatMarcaDTO>("catalogos/nuevamarca", crearCatMarcaDTO);
            if (response == null)
            {
                await DisplayAlert("Error", "No se pudo crear la marca.", "OK");
                return;
            }

            await DisplayAlert("Éxito", "Marca creada correctamente.", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }
    }
}