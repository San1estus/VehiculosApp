using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using VehiculosMAUI.Services.HttpServices;
using VehiculosMAUI.DTOs;

namespace VehiculosMAUI.Views;

[QueryProperty(nameof(VehiculoId), "id")]
public partial class DetalleVehiculoPage : ContentPage
{
	private string? _vehiculoId;

	public DetalleVehiculoPage()
	{
		InitializeComponent();
	}

	public string? VehiculoId
	{
		get => _vehiculoId;
		set
		{
			_vehiculoId = value;
			_ = LoadDetalleAsync();
		}
	}

	private async Task LoadDetalleAsync()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(_vehiculoId))
				return;

			if (!int.TryParse(_vehiculoId, out int id))
				return;

			var api = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(IApiService)) as IApiService;
			if (api == null)
				return;

            // Obtenemos la lista desde la BD y buscamos por id
			var lista = await api.GetAsync<List<VehiculoDTO>>("vehiculo/fromdb");
			if (lista == null)
				return;

			var veh = lista.FirstOrDefault(v => v.Id == id);
			if (veh == null)
				return;

			var placas = veh.Placas ?? string.Empty;
			var modelo = veh.Modelo ?? string.Empty;
			var year = veh.Year ?? string.Empty;
			var marca = veh.Marca?.Marca ?? $"(MarcaId: {veh.MarcaId})";

			lblPlacas.Text = $"Placas: {placas}";
			lblMarca.Text = $"Marca: {marca}";
			lblModelo.Text = $"Modelo: {modelo}";
			lblYear.Text = $"Año: {year}";
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"No se pudo cargar el detalle: {ex.Message}", "OK");
		}
	}

	private class VehiculoDto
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
