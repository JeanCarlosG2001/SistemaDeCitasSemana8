namespace AppCitas;

public partial class MainPage : ContentPage
{
    // Hacemos que la página pida el nombre de usuario al ser creada
    public MainPage(string nombreUsuario)
    {
        InitializeComponent();
        // Ponemos el saludo personalizado
        SaludoLabel.Text = $"¡Hola, {nombreUsuario}!";

        // Ocultamos el botón "Atrás" en el menú principal
        NavigationPage.SetHasBackButton(this, false);
    }

    // Cerebro para el botón de Meretrices
    private async void OnMeretricesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MeretricesPage());
    }

    // Cerebro para el botón de Clientes
    private async void OnClientesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ClientesPage());
    }

    // Cerebro para el botón de Ventas
    private async void OnVentasClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new VentasPage());
    }

    // Cerebro para el botón de Reportes
    private async void OnReportesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReportesPage());
    }
}