using SQLite;
using Contact = Lab3.Models.Contact;

namespace Lab3.Data;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private Task? _initialization;

    public string DatabasePath { get; }

    public DatabaseService(string dbPath)
    {
        DatabasePath = dbPath;
        _database = new SQLiteAsyncConnection(dbPath);
    }

    public Task InitializeAsync()
    {
        return _initialization ??= _database.CreateTableAsync<Contact>();
    }

    public async Task<List<Contact>> GetContactsAsync()
    {
        await InitializeAsync();
        return await _database.Table<Contact>().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Contact?> GetContactAsync(int id)
    {
        await InitializeAsync();
        return await _database.Table<Contact>()
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveContactAsync(Contact contact)
    {
        await InitializeAsync();
        if (contact.Id == 0)
            return await _database.InsertAsync(contact);
        return await _database.UpdateAsync(contact);
    }

    public async Task<int> DeleteContactAsync(Contact contact)
    {
        await InitializeAsync();
        return await _database.DeleteAsync(contact);
    }
}