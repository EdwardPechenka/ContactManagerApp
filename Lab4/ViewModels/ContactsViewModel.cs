using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using Lab4.Models;
using Lab4.Services;

namespace Lab4.ViewModels;

public class ContactsViewModel : INotifyPropertyChanged
{
    private readonly RestService _service;
    private List<ContactUser> _allContacts = new();
    private bool _isBusy;
    private string _searchQuery = string.Empty;
    private string _lastStatus = "Очікування запиту до REST API...";

    public ObservableCollection<ContactUser> Contacts { get; } = new();

    public string ApiBaseUrl => RestService.BaseUrl;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy != value)
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }
    }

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

    public string LastStatus
    {
        get => _lastStatus;
        set
        {
            if (_lastStatus != value)
            {
                _lastStatus = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand LoadCommand { get; }
    public ICommand DeleteCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ContactsViewModel(RestService service)
    {
        _service = service;
        LoadCommand = new Command(async () => await LoadContactsAsync());
        DeleteCommand = new Command<ContactUser>(async contact => await DeleteContactAsync(contact));
    }

    public async Task LoadContactsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            var result = await _service.GetContactsAsync();
            _allContacts = result.Data;
            ApplyFilter();
            LastStatus = $"HTTP {result.Method} {result.Endpoint} → {result.StatusText} (отримано: {result.Data.Count})";
        }
        catch (HttpRequestException ex)
        {
            LastStatus = $"Помилка мережі/HTTP: {ex.Message}";
            await ShowAlertAsync("Помилка з'єднання", "Не вдалося отримати дані із сервера. Перевірте підключення до мережі.");
        }
        catch (TaskCanceledException)
        {
            LastStatus = "Помилка: перевищено час очікування відповіді сервера.";
            await ShowAlertAsync("Час очікування", "Сервер не відповідає.");
        }
        catch (JsonException)
        {
            LastStatus = "Помилка: некоректний формат JSON-відповіді.";
            await ShowAlertAsync("Помилка даних", "Не вдалося розібрати JSON-відповідь сервера.");
        }
        catch (Exception ex)
        {
            LastStatus = $"Помилка: {ex.Message}";
            await ShowAlertAsync("Помилка", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<ApiResult<ContactUser?>?> FetchContactDetailsAsync(int id)
    {
        try
        {
            var result = await _service.GetContactAsync(id);
            LastStatus = $"HTTP {result.Method} {result.Endpoint} → {result.StatusText}";
            return result;
        }
        catch (HttpRequestException ex)
        {
            LastStatus = $"HTTP GET /users/{id} → помилка ({ex.StatusCode?.ToString() ?? "мережа"})";
            return null;
        }
        catch (TaskCanceledException)
        {
            LastStatus = $"HTTP GET /users/{id} → час очікування вичерпано";
            return null;
        }
    }

    public async Task<ApiResult<ContactUser>?> CreateContactAsync(ContactUser contact)
    {
        if (IsBusy)
            return null;

        try
        {
            IsBusy = true;
            var result = await _service.CreateContactAsync(contact);
            _allContacts.Insert(0, result.Data);
            ApplyFilter();
            LastStatus = $"HTTP {result.Method} {result.Endpoint} → {result.StatusText} (ID: {result.Data.Id})";
            return result;
        }
        catch (HttpRequestException ex)
        {
            LastStatus = $"Помилка POST /users: {ex.Message}";
            await ShowAlertAsync("Помилка з'єднання", "Не вдалося надіслати POST-запит до сервера.");
            return null;
        }
        catch (TaskCanceledException)
        {
            LastStatus = "Помилка POST /users: тайм-аут.";
            await ShowAlertAsync("Час очікування", "Сервер не відповідає.");
            return null;
        }
        catch (Exception ex)
        {
            LastStatus = $"Помилка POST /users: {ex.Message}";
            await ShowAlertAsync("Помилка", ex.Message);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<ApiResult<ContactUser>?> UpdateContactAsync(ContactUser contact)
    {
        if (IsBusy)
            return null;

        try
        {
            IsBusy = true;
            var result = await _service.UpdateContactAsync(contact);
            int idx = _allContacts.FindIndex(c => c.Id == contact.Id);
            if (idx >= 0)
                _allContacts[idx] = result.Data;
            ApplyFilter();
            LastStatus = $"HTTP {result.Method} {result.Endpoint} → {result.StatusText}";
            return result;
        }
        catch (HttpRequestException ex)
        {
            LastStatus = $"Помилка PUT /users/{contact.Id}: {ex.Message}";
            await ShowAlertAsync(
                "Помилка HTTP",
                $"Не вдалося виконати PUT /users/{contact.Id}. Деталі: {ex.Message}");
            return null;
        }
        catch (TaskCanceledException)
        {
            LastStatus = $"Помилка PUT /users/{contact.Id}: тайм-аут.";
            await ShowAlertAsync("Час очікування", "Сервер не відповідає.");
            return null;
        }
        catch (Exception ex)
        {
            LastStatus = $"Помилка PUT /users/{contact.Id}: {ex.Message}";
            await ShowAlertAsync("Помилка", ex.Message);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteContactAsync(ContactUser? contact)
    {
        if (contact is null || IsBusy)
            return;

        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is not null)
        {
            bool confirm = await page.DisplayAlert(
                "Підтвердження",
                $"Надіслати DELETE /users/{contact.Id} для контакту «{contact.Name}»?",
                "Так",
                "Ні");
            if (!confirm)
                return;
        }

        try
        {
            IsBusy = true;
            var result = await _service.DeleteContactAsync(contact.Id);
            _allContacts.RemoveAll(c => c.Id == contact.Id);
            Contacts.Remove(contact);
            LastStatus = $"HTTP {result.Method} {result.Endpoint} → {result.StatusText}";
            await ShowAlertAsync("Успішно", $"Запит DELETE {result.Endpoint} виконано ({result.StatusText}).");
        }
        catch (HttpRequestException ex)
        {
            LastStatus = $"Помилка DELETE /users/{contact.Id}: {ex.Message}";
            await ShowAlertAsync("Помилка з'єднання", "Не вдалося виконати DELETE-запит.");
        }
        catch (TaskCanceledException)
        {
            LastStatus = $"Помилка DELETE /users/{contact.Id}: тайм-аут.";
            await ShowAlertAsync("Час очікування", "Сервер не відповідає.");
        }
        catch (Exception ex)
        {
            LastStatus = $"Помилка DELETE: {ex.Message}";
            await ShowAlertAsync("Помилка", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public static string? Validate(string name, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            return "Введіть коректне ім'я (мінімум 2 символи).";

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
            return "Введіть коректну електронну пошту.";

        if (string.IsNullOrWhiteSpace(phone) ||
            phone.Length < 10 ||
            !phone.All(c => char.IsDigit(c) || "+- ().xX".Contains(c)))
            return "Введіть коректний номер телефону (мінімум 10 символів).";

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
                (c.Email?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Phone?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.CompanyName?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));

        foreach (var item in filtered)
            Contacts.Add(item);
    }

    private static async Task ShowAlertAsync(string title, string message)
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is not null)
            await page.DisplayAlert(title, message, "OK");
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}