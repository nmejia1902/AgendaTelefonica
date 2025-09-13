using AgendaTelefonica.Views;

namespace AgendaTelefonica;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ContactDetailPage), typeof(ContactDetailPage));
    }
}