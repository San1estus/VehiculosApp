using System;
using System.Collections.Generic;
using System.Text;

namespace VehiculosMAUI.Pages
{
    public partial class ListaVehiculosPage : ContentPage
    {
        public ListaVehiculosPage()
        {
            InitializeComponent();
        }
        private async void Registrar_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RegistrarVehiculoPage));
        }

        private async void Detalle_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DetalleVehiculoPage));
        }
    }
}
