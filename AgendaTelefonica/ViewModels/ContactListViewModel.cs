using AgendaTelefonica.Models;
using AgendaTelefonica.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AgendaTelefonica.ViewModels;

public class ContactListViewModel : BaseViewModel
{
    private readonly ContactService _contactService;
    private ObservableCollection<Contacto> _contactos;
    private Contacto _contactoSeleccionado;

    public ObservableCollection<Contacto> Contactos
    {
        get => _contactos;
        set => SetProperty(ref _contactos, value);
    }

    public Contacto ContactoSeleccionado
    {
        get => _contactoSeleccionado;
        set
        {
            SetProperty(ref _contactoSeleccionado, value);
            if (value != null)
                EditarContacto(value);
        }
    }

    public ICommand AgregarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand CargarContactosCommand { get; }

    public ContactListViewModel(ContactService contactService)
    {
        _contactService = contactService;
        AgregarCommand = new Command(AgregarContacto);
        EditarCommand = new Command<Contacto>(EditarContacto);
        EliminarCommand = new Command<Contacto>(EliminarContacto);
        CargarContactosCommand = new Command(CargarContactos);

        Contactos = new ObservableCollection<Contacto>();
        CargarContactos();
    }

    public async void CargarContactos()
    {
        var contactosList = await _contactService.GetContactos();
        Contactos.Clear();
        foreach (var contacto in contactosList)
        {
            Contactos.Add(contacto);
        }
    }

    private async void AgregarContacto()
    {
        await Shell.Current.GoToAsync("ContactDetailPage");
    }

    private async void EditarContacto(Contacto contacto)
    {
        if (contacto == null) return;

        var navigationParameter = new Dictionary<string, object>
        {
            { "Contacto", contacto }
        };

        await Shell.Current.GoToAsync("ContactDetailPage", navigationParameter);
    }

    private async void EliminarContacto(Contacto contacto)
    {
        if (contacto == null) return;

        bool confirmar = await Application.Current.MainPage.DisplayAlert(
            "Eliminar contacto",
            $"¿Estás seguro de eliminar a {contacto.Nombre}?",
            "Sí", "No");

        if (confirmar)
        {
            await _contactService.DeleteContacto(contacto);
            CargarContactos();
        }
    }
}
