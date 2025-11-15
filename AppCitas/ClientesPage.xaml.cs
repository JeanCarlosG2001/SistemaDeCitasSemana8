using AppCitas.Models; // ¡Importante para usar el molde "Cliente"!

namespace AppCitas;

public partial class ClientesPage : ContentPage
{
    public ClientesPage()
    {
        InitializeComponent();
    }

    // Esto se ejecuta cada vez que la página aparece
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarLista(); // Llama al método que carga los datos
    }

    // Cerebro para cargar la lista desde la base de datos
    private async Task CargarLista()
    {
        var lista = await DatabaseService.GetClientes(); // Pide los clientes al guardián
        ClientesListView.ItemsSource = lista; // Los muestra en la lista
    }

    // Cerebro para el botón "Agregar"
    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        // Revisa que las cajas de texto no estén vacías
        if (string.IsNullOrEmpty(NombreEntry.Text) || string.IsNullOrEmpty(TelefonoEntry.Text))
        {
            await DisplayAlert("Error", "Debe llenar el nombre y el teléfono", "OK");
            return;
        }

        // Crea un nuevo cliente con los datos de las cajas
        var nuevo = new Cliente
        {
            Nombre = NombreEntry.Text,
            Telefono = TelefonoEntry.Text
        };

        // Le pasa el nuevo cliente al guardián para que lo guarde
        await DatabaseService.AddCliente(nuevo);

        // Limpia las cajas de texto
        NombreEntry.Text = string.Empty;
        TelefonoEntry.Text = string.Empty;

        // Recarga la lista para ver el nuevo cliente
        await CargarLista();
    }

    // Cerebro para el botón "Eliminar" (dentro de la lista)
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        // Obtiene el ID del cliente que queremos borrar
        var boton = (Button)sender;
        var id = (int)boton.CommandParameter;

        // Pregunta si está seguro
        bool seguro = await DisplayAlert("Confirmar", "¿Seguro que desea eliminar este cliente?", "Sí", "No");

        if (seguro)
        {
            // Le dice al guardián que borre ese ID
            await DatabaseService.DeleteCliente(id);
            // Recarga la lista
            await CargarLista();
        }
    }
}