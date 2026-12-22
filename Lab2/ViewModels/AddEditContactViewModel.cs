using System.Windows.Input;
using Lab2.Models;
using Lab2.Services;

namespace Lab2.ViewModels;

public class AddEditContactViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ContactService _service;
    private int _editingId;
    private string _pageHeading = "Новий контакт";
    private string _name = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _category = "Робота";
    private bool _isFavorite;

    public List<string> Categories { get; } = new()
    {
        "Робота", "Навчання", "Сім'я", "Друзі"
    };

    public string PageHeading
    {
        get => _pageHeading;
        set => SetProperty(ref _pageHeading, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddEditContactViewModel(ContactService service)
    {
        _service = service;
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var rawId) &&
            int.TryParse(rawId?.ToString(), out int id))
        {
            var existing = _service.GetById(id);
            if (existing is not null)
            {
                _editingId = existing.Id;
                PageHeading = "Редагування контакту";
                Name = existing.Name;
                Phone = existing.Phone;
                Email = existing.Email;
                Category = existing.Category;
                IsFavorite = existing.IsFavorite;
                return;
            }
        }

        _editingId = 0;
        PageHeading = "Новий контакт";
        Name = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        Category = Categories[0];
        IsFavorite = false;
    }

    private async Task SaveAsync()
    {
        string trimmedName = Name.Trim();
        string trimmedPhone = Phone.Trim();
        string trimmedEmail = Email.Trim();

        if (string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length < 2)
        {
            await Shell.Current.DisplayAlert("Помилка", "Введіть коректне ім'я (мінімум 2 символи).", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(trimmedPhone) ||
            trimmedPhone.Length < 10 ||
            !trimmedPhone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' '))
        {
            await Shell.Current.DisplayAlert("Помилка", "Введіть коректний номер телефону (мінімум 10 символів).", "OK");
            return;
        }

        if (!string.IsNullOrWhiteSpace(trimmedEmail) && !trimmedEmail.Contains('@'))
        {
            await Shell.Current.DisplayAlert("Помилка", "Введіть коректну електронну пошту.", "OK");
            return;
        }

        var item = new ContactItem
        {
            Id = _editingId,
            Name = trimmedName,
            Phone = trimmedPhone,
            Email = trimmedEmail,
            Category = string.IsNullOrWhiteSpace(Category) ? "Робота" : Category,
            IsFavorite = IsFavorite
        };

        if (_editingId == 0)
            _service.AddContact(item);
        else
            _service.UpdateContact(item);

        await Shell.Current.DisplayAlert("Успішно", "Контакт збережено!", "OK");
        await Shell.Current.GoToAsync("..");
    }
}