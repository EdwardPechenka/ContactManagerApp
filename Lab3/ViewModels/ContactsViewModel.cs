using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Lab3.Data;
using Contact = Lab3.Models.Contact;

namespace Lab3.ViewModels;

public class ContactsViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;
    private List<Contact> _allContacts = new();
    private string _searchQuery = string.Empty;

    public ObservableCollection<Contact> Contacts { get; } = new();

    public string DatabasePath => _database.DatabasePath;

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (_searchQuery != value)
            {
                _searchQuery = value ?? string.Empty;
                OnPropertyChanged();
                ApplyFilter();
            }
        }
    }

    public ICommand LoadCommand { get; }
    public ICommand DeleteCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ContactsViewModel(DatabaseService database)
    {
        _database = database;
        LoadCommand = new Command(async () => await LoadContactsAsync());
        DeleteCommand = new Command<Contact>(async contact => await DeleteContactAsync(contact));
    }

    public async Task LoadContactsAsync()
    {
        _allContacts = await _database.GetContactsAsync();
        ApplyFilter();
    }

    public Task<Contact?> GetContactAsync(int id) =>
        _database.GetContactAsync(id);

    public async Task SaveContactAsync(Contact contact)
    {
        await _database.SaveContactAsync(contact);
    }

    public async Task DeleteContactAsync(Contact? contact)
    {
        if (contact is null)
            return;

        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is not null)
        {
            bool confirm = await page.DisplayAlert(
                "Підтвердження",
                $"Видалити контакт «{contact.Name}»?",
                "Так",
                "Ні");
            if (!confirm)
                return;
        }

        await _database.DeleteContactAsync(contact);
        _allContacts.RemoveAll(c => c.Id == contact.Id);
        Contacts.Remove(contact);
    }

    public static string? Validate(string name, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            return "Введіть коректне ім'я (мінімум 2 символи).";

        if (string.IsNullOrWhiteSpace(phone) ||
            phone.Length < 10 ||
            !phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' ' || c == '(' || c == ')'))
            return "Введіть коректний номер телефону (мінімум 10 символів).";

        if (!string.IsNullOrWhiteSpace(email) && (!email.Contains('@') || !email.Contains('.')))
            return "Введіть коректну електронну пошту.";

        return null;
    }

    private void ApplyFilter()
    {
        Contacts.Clear();
        string query = _searchQuery.Trim();
        var filtered = string.IsNullOrEmpty(query)
            ? _allContacts
            : _allContacts.Where(c =>
                (c.Name?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Phone?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Email?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));

        foreach (var contact in filtered)
            Contacts.Add(contact);
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}