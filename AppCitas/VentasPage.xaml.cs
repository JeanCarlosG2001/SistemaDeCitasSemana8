using AppCitas.Models; // ¡Importante para usar el molde "Venta"!

namespace AppCitas;

public partial class VentasPage : ContentPage
{
    public VentasPage()
    {
        InitializeComponent();
    }

    // Se ejecuta cuando la página aparece
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarLista(); // Carga las ventas
    }

    // Cerebro que carga la lista de ventas
    private async Task CargarLista()
    {
        var lista = await DatabaseService.GetVentas();
        VentasListView.ItemsSource = lista;
    }

    // Cerebro para el botón "Agregar Venta de Prueba"
    private async void OnAgregarVentaTestClicked(object sender, EventArgs e)
    {
        // NOTA: Esto fallará si no existe un Cliente con Id=1 
        // y una Meretriz con Id=1. 
        // ¡Asegúrate de crear al menos uno de cada uno en sus páginas!

        var venta = new Venta
        {
            ClienteId = 1,      // ID de prueba
            MeretrizId = 1,     // ID de prueba
            Monto = 100,        // Monto de prueba
            Fecha = DateTime.Now
        };

        // Le pedimos al guardián que la guarde
        await DatabaseService.AddVenta(venta);

        // Recargamos la lista para ver la nueva venta
        await CargarLista();
    }

    // Cerebro para el botón "Eliminar" (dentro de la lista)
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        // Obtiene el ID de la venta
        var boton = (Button)sender;
        var id = (int)boton.CommandParameter;

        // Pide confirmación
        bool seguro = await DisplayAlert("Confirmar", "¿Seguro que desea eliminar esta venta?", "Sí", "No");

        if (seguro)
        {
            // Le dice al guardián que la borre
            await DatabaseService.DeleteVenta(id);
            // Recarga la lista
            await CargarLista();
        }
    }
}