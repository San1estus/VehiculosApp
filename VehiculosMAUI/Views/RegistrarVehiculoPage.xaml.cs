using VehiculosMAUI.DTOs;
using VehiculosMAUI.Services.HttpServices;

namespace VehiculosMAUI.Views;

[QueryProperty(nameof(VehiculoId), "id")]
public partial class RegistrarVehiculoPage : ContentPage
{
    private readonly IApiService apiService;
    private int? editingVehiculoId = null;
    private string? _vehiculoId;

    public string? VehiculoId
    {
        get => _vehiculoId;
        set
        {
            _vehiculoId = value;
            _ = LoadVehiculoForEditFromQueryAsync();
        }
    }

    public RegistrarVehiculoPage(IApiService apiService)
	{
		InitializeComponent();
        this.apiService = apiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var marcas = await apiService.GetAsync<List<MarcaDTO>>("catalogos/marcas");

            pickerMarca.ItemsSource = marcas;
            pickerMarca.ItemDisplayBinding = new Binding("Marca");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudieron cargar las marcas: {ex.Message}", "OK");
        }
    }
    private async void Registrar_Clicked(object sender, EventArgs e)
    {
        // Validaciones básicas
        if (string.IsNullOrWhiteSpace(txtPlacas.Text) || string.IsNullOrWhiteSpace(txtModelo.Text) || string.IsNullOrWhiteSpace(txtYear.Text))
        {
            await DisplayAlert("Validación", "Por favor complete todos los campos.", "OK");
            return;
        }

        if (!int.TryParse(txtYear.Text, out int parsedYear))
        {
            await DisplayAlert("Validación", "El año no es válido.", "OK");
            return;
        }

        var selectedMarca = pickerMarca.SelectedItem as MarcaDTO;
        if (selectedMarca == null)
        {
            await DisplayAlert("Validación", "Seleccione una marca.", "OK");
            return;
        }

        var crearVehiculoDTO = new CrearVehiculoDTO
        {
            Placas = txtPlacas.Text,
            Modelo = txtModelo.Text,
            Year = txtYear.Text,
            MarcaId = selectedMarca.Id // Pasar desde el backend marca y ID.
        };

        try
        {
            if (editingVehiculoId.HasValue)
            {
                // Actualizar
                var veh = new VehiculosMAUI.DTOs.VehiculoDTO
                {
                    Id = editingVehiculoId.Value,
                    MarcaId = crearVehiculoDTO.MarcaId,
                    Modelo = crearVehiculoDTO.Modelo,
                    Year = crearVehiculoDTO.Year,
                    Placas = crearVehiculoDTO.Placas
                };

                var result = await apiService.PutAsync<VehiculosMAUI.DTOs.VehiculoDTO>("vehiculo/actualizarvehiculo", veh.Id, veh);
                if (result == null)
                {
                    await DisplayAlert("Error", "No se pudo actualizar el vehículo.", "OK");
                    return;
                }

                await DisplayAlert("Éxito", "Vehículo actualizado correctamente.", "OK");
                await Navigation.PopAsync();
                return;
            }

            var response = await apiService.PostAsync<CrearVehiculoDTO>("vehiculo/nuevovehiculo", crearVehiculoDTO);
            if (response == null)
            {
                await DisplayAlert("Error", "No se pudo registrar el vehículo.", "OK");
                return;
            }

            await DisplayAlert("Éxito", "Vehículo registrado correctamente.", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }
    }

    private async Task LoadVehiculoForEdit(int id)
    {
        try
        {
            // Obtener lista desde el endpoint fromdb y buscar por id (evitar posibles ciclos de serialización)
            var lista = await apiService.GetAsync<List<VehiculosMAUI.DTOs.VehiculoDTO>>("vehiculo/fromdb");
            if (lista == null)
                return;

            var veh = lista.FirstOrDefault(v => v.Id == id);
            if (veh == null)
                return;

            editingVehiculoId = veh.Id;
            txtPlacas.Text = veh.Placas;
            txtModelo.Text = veh.Modelo;
            txtYear.Text = veh.Year;

            var marcas = pickerMarca.ItemsSource as List<MarcaDTO>;
            if (marcas != null)
            {
                var selected = marcas.FirstOrDefault(m => m.Id == veh.MarcaId);
                if (selected != null)
                    pickerMarca.SelectedItem = selected;
            }
        }
        catch
        {
            // ignorar
        }
    }

    private async Task LoadVehiculoForEditFromQueryAsync()
    {
        if (string.IsNullOrWhiteSpace(VehiculoId))
            return;
        if (!int.TryParse(VehiculoId, out var id))
            return;

        await LoadVehiculoForEdit(id);
    }
}