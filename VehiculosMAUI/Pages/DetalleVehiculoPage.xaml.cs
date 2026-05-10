using System;
using System.Collections.Generic;
using System.Text;

namespace VehiculosMAUI.Pages
{
    public partial class DetalleVehiculoPage : ContentPage
    {
        public DetalleVehiculoPage()
        {
            InitializeComponent();
        }
        private async void Historial_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(HistorialPage));
        }

        private async void Mantenimiento_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RegistrarMantenimientoPage));
        }
    }
}
