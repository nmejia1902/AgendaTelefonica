using SQLite;

namespace AgendaTelefonica.Models;

public class Contacto
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nombre { get; set; }

    [NotNull]
    public string Telefono { get; set; }

    public string Correo { get; set; }
}
