using AgendaTelefonica.ViewModels;

namespace AgendaTelefonica.Views;

public partial class MainPage : ContentPage
{
    public MainPage(ContactListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ContactListViewModel)BindingContext).CargarContactos();
    }
}