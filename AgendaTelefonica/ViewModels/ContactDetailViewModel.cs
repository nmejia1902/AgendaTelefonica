using AgendaTelefonica.Models;
using AgendaTelefonica.Services;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;

namespace AgendaTelefonica.ViewModels;

public class ContactDetailViewModel : BaseViewModel
{
    private readonly ContactService _contactService;
    private Contacto _contacto;
    private string _nombre;
    private string _telefono;
    private string _correo;
    private int _id;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "El teléfono solo debe contener números")]
    public string Telefono
    {
        get => _telefono;
        set => SetProperty(ref _telefono, value);
    }

    [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
    public string Correo
    {
        get => _correo;
        set => SetProperty(ref _correo, value);
    }

    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }

    public ContactDetailViewModel(ContactService contactService)
    {
        _contactService = contactService;
        GuardarCommand = new Command(GuardarContacto);
        CancelarCommand = new Command(Cancelar);

        _contacto = new Contacto();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query != null && query.ContainsKey("Contacto"))
        {
            _contacto = query["Contacto"] as Contacto;
            if (_contacto != null)
            {
                Id = _contacto.Id;
                Nombre = _contacto.Nombre;
                Telefono = _contacto.Telefono;
                Correo = _contacto.Correo;
            }
        }
    }

    private async void GuardarContacto()
    {
        // Validaciones
        var context = new ValidationContext(this);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(this, context, results, true);

        if (!isValid)
        {
            string errors = string.Join("\n", results.Select(r => r.ErrorMessage));
            await Application.Current.MainPage.DisplayAlert("Error", errors, "OK");
            return;
        }

        _contacto.Nombre = Nombre;
        _contacto.Telefono = Telefono;
        _contacto.Correo = Correo;

        if (_contacto.Id == 0)
            await _contactService.AddContacto(_contacto);
        else
            await _contactService.UpdateContacto(_contacto);

        await Shell.Current.GoToAsync("..");
    }

    private async void Cancelar()
    {
        await Shell.Current.GoToAsync("..");
    }
}