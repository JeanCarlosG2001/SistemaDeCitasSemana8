using AppCitas.Models;

namespace AppCitas;

public partial class MeretricesPage : ContentPage
{
    public MeretricesPage()
    {
        InitializeComponent();
    }

    // Esto se ejecuta CADA VEZ que la página aparece
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarLista();
    }

    // Cerebro para cargar la lista
    private async Task CargarLista()
    {
        var lista = await DatabaseService.GetMeretrices();
        MeretricesListView.ItemsSource = lista;
    }

    // Cerebro para el botón "Agregar"
    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(NombreEntry.Text) || string.IsNullOrEmpty(EdadEntry.Text))
        {
            await DisplayAlert("Error", "Debe llenar el nombre y la edad", "OK");
            return;
        }

        var nueva = new Meretriz
        {
            Nombre = NombreEntry.Text,
            Edad = int.Parse(EdadEntry.Text)
        };

        await DatabaseService.AddMeretriz(nueva);

        // Limpiar cajas de texto
        NombreEntry.Text = string.Empty;
        EdadEntry.Text = string.Empty;

        // Recargar la lista
        await CargarLista();
    }

    // Cerebro para el botón "Eliminar" (dentro de la lista)
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        // Obtenemos el botón que fue presionado
        var boton = (Button)sender;

        // Obtenemos el ID que guardamos en el "CommandParameter" en el XAML
        var id = (int)boton.CommandParameter;

        // Pedimos confirmación
        bool seguro = await DisplayAlert("Confirmar", "¿Seguro que desea eliminar?", "Sí", "No");

        if (seguro)
        {
            await DatabaseService.DeleteMeretriz(id);
            await CargarLista();
        }
    }
}