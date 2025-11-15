using AppCitas.Models; // Para usar el molde de Usuario

namespace AppCitas;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        // Ocultamos la barra de navegación en el Login
        NavigationPage.SetHasNavigationBar(this, false);
    }

    // Esto se ejecuta cuando el usuario presiona el botón
    private async void OnLoginButtonClicked(object sender, EventArgs e)
    {
        // 1. Crear un usuario "admin" la primera vez (solo para probar)
        var admin = await DatabaseService.GetUsuario("admin");
        if (admin == null)
        {
            await DatabaseService.AddUsuario(new Usuario
            {
                NombreUsuario = "admin",
                Contrasena = "123"
            });
        }

        // 2. Leer lo que escribió el usuario
        var usuario = UsuarioEntry.Text;
        var contra = ContraEntry.Text;

        // 3. Validar con el guardián
        var usuarioValido = await DatabaseService.ValidarUsuario(usuario, contra);

        if (usuarioValido != null)
        {
            // ¡Sí existe! Lo mandamos al salón principal
            // Pasamos el nombre de usuario a la siguiente página
            await Navigation.PushAsync(new MainPage(usuarioValido.NombreUsuario));
        }
        else
        {
            // ¡Error! Le mostramos una alerta
            await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
        }
    }
}