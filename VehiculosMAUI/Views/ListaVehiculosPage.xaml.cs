using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using VehiculosMAUI.Services.HttpServices;

namespace VehiculosMAUI.Views;

public partial class ListaVehiculosPage : ContentPage
{
    private readonly IApiService apiService;
    private List<VehiculoViewModel> vehiculos = new();

    public class VehiculoViewModel
    {
        public int Id { get; set; }
        public string Placas { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Year { get; set; }
        public string DisplayTitle => $"{Placas} - {Marca}";
        public string DisplayDetails => $"{Modelo} - {Year}";
    }

    public ListaVehiculosPage()
    {
        InitializeComponent();

        apiService = Application.Current?.Handler?.MauiContext?.Services.GetService<IApiService>();

        this.Appearing += ListaVehiculosPage_Appearing;
    }

    private async void Agregar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegistrarVehiculoPage));
    }

    private async void ListaVehiculosPage_Appearing(object? sender, EventArgs e)
    {
        await CargarVehiculosAsync();
    }

    private async Task CargarVehiculosAsync()
    {
        try
        {
            if (apiService == null)
                return;

            // Traer vehiculos desde el backend (desde la base de datos)
            var resultado = await apiService.GetAsync<List<VehiculoDtoFromApi>>("vehiculo/fromdb");

            if (resultado == null)
                return;

            vehiculos = resultado.Select(v => new VehiculoViewModel
            {
                Id = v.Id,
                Placas = v.Placas,
                Marca = v.Marca?.Marca ?? string.Empty,
                Modelo = v.Modelo,
                Year = v.Year
            }).ToList();

            collectionViewVehiculos.ItemsSource = vehiculos;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudieron cargar los vehículos: {ex.Message}", "OK");
        }
    }

    private void Detalle_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.CommandParameter is int id)
        {
            Shell.Current.GoToAsync($"{nameof(DetalleVehiculoPage)}?id={id}");
        }
    }

    private async void Editar_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.CommandParameter is int id)
        {
            // Navegar a la misma página de registrar pero pasando el id para editar
            await Shell.Current.GoToAsync($"{nameof(RegistrarVehiculoPage)}?id={id}");
        }
    }

    private async void Eliminar_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.CommandParameter is int id)
        {
            var toDelete = vehiculos.FirstOrDefault(v => v.Id == id);
            if (toDelete == null)
                return;

            if (!await DisplayAlert("Eliminar", $"¿Eliminar vehículo {toDelete.Placas}?", "Sí", "No"))
                return;

            try
            {
                // Llamar al API para eliminar
                var veh = new { Id = id };
                var success = await apiService.DeleteAsync("vehiculo/eliminarvehiculo", id);
                if (success)
                {
                    vehiculos.Remove(toDelete);
                    collectionViewVehiculos.ItemsSource = null;
                    collectionViewVehiculos.ItemsSource = vehiculos;
                    await DisplayAlert("Éxito", "Vehículo eliminado.", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo eliminar el vehículo.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
        }
    }

    private class VehiculoDtoFromApi
    {
        public int Id { get; set; }
        public int MarcaId { get; set; }
        public MarcaNested? Marca { get; set; }
        public string Modelo { get; set; }
        public string Year { get; set; }
        public string Placas { get; set; }

        public class MarcaNested
        {
            public int Id { get; set; }
            public string Marca { get; set; }
        }
    }
}
