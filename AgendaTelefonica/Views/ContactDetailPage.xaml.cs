using AgendaTelefonica.ViewModels;

namespace AgendaTelefonica.Views;

public partial class ContactDetailPage : ContentPage
{
    public ContactDetailPage(ContactDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}