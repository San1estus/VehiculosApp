using VehiculosMAUI.Views;
using VehiculosMAUI.Views.Catalogos;

namespace VehiculosMAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(CatMarcaPage), typeof(Views.Catalogos.CatMarcaPage));
            Routing.RegisterRoute(nameof(RegistrarVehiculoPage), typeof(Views.RegistrarVehiculoPage));
            Routing.RegisterRoute(nameof(DetalleVehiculoPage), typeof(Views.DetalleVehiculoPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(Views.LoginPage));
        }
    }
}
