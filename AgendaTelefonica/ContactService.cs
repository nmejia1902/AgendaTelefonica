using SQLite;
using AgendaTelefonica.Models;
using System.Collections.ObjectModel;

namespace AgendaTelefonica.Services;

public class ContactService
{
    private SQLiteAsyncConnection _dbConnection;

    public ContactService()
    {
        SetUpDb();
    }

    private async void SetUpDb()
    {
        if (_dbConnection == null)
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Contactos.db3");
            _dbConnection = new SQLiteAsyncConnection(dbPath);
            await _dbConnection.CreateTableAsync<Contacto>();
        }
    }

    public async Task<int> AddContacto(Contacto contacto)
    {
        return await _dbConnection.InsertAsync(contacto);
    }

    public async Task<int> UpdateContacto(Contacto contacto)
    {
        return await _dbConnection.UpdateAsync(contacto);
    }

    public async Task<int> DeleteContacto(Contacto contacto)
    {
        return await _dbConnection.DeleteAsync(contacto);
    }

    public async Task<List<Contacto>> GetContactos()
    {
        return await _dbConnection.Table<Contacto>().ToListAsync();
    }

    public async Task<Contacto> GetContactoById(int id)
    {
        return await _dbConnection.Table<Contacto>().Where(x => x.Id == id).FirstOrDefaultAsync();
    }
}