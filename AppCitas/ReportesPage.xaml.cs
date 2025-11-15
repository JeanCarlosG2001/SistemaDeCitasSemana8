namespace AppCitas;

public partial class ReportesPage : ContentPage
{
    public ReportesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Pedimos los conteos al guardián
        int totalMeretrices = await DatabaseService.CountMeretrices();
        int totalClientes = await DatabaseService.CountClientes();
        int totalVentas = await DatabaseService.CountVentas();

        // Actualizamos las etiquetas
        TotalMeretricesLabel.Text = totalMeretrices.ToString();
        TotalClientesLabel.Text = totalClientes.ToString();
        TotalVentasLabel.Text = totalVentas.ToString();
    }
}