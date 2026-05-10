using VehiculosMAUI.DTOs;
using VehiculosMAUI.Services.HttpServices;

namespace VehiculosMAUI.Views;

public partial class LoginPage : ContentPage
{
    private readonly IApiService apiService;

    public LoginPage(IApiService apiService)
    {
        InitializeComponent();
        this.apiService = apiService;
    }
    private async void Login_Clicked(object sender, EventArgs e)
    {
        UserCredentialsDTO credentialsDTO = new UserCredentialsDTO
        {
            username = txtUsuario.Text,
            password = txtPassword.Text
        };
        var respuesta = await apiService.PostAsync<TokenDTO>("auth/login", credentialsDTO);

        if (respuesta == null)
        {
            lblToken.Text = $"Token: {respuesta.token}";
            await SecureStorage.SetAsync("auth_token", respuesta.token);
        }
    }
}