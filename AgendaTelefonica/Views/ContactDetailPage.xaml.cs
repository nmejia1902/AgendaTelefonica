using AgendaTelefonica.ViewModels;

namespace AgendaTelefonica.Views;

public partial class ContactDetailPage : ContentPage
{
    public ContactDetailPage(ContactDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // No necesitamos procesar parámetros manualmente aquí
        // IQueryAttributable se encarga automáticamente en el ViewModel
    }
}