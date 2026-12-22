using System.Windows.Input;
using Lab2.Services;
using Lab2.Views;

namespace Lab2.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly ContactService _service;

    public string PageTitle => "Менеджер контактів";
    public string WelcomeMessage => "Вітаємо у застосунку для керування контактами!";
    public string ContactsCountText => $"Кількість контактів: {_service.Contacts.Count}";

    public ICommand OpenContactsCommand { get; }
    public ICommand OpenAddContactCommand { get; }
    public ICommand OpenAboutCommand { get; }

    public MainViewModel(ContactService service)
    {
        _service = service;
        _service.Contacts.CollectionChanged += (_, _) => OnPropertyChanged(nameof(ContactsCountText));

        OpenContactsCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(ContactsPage)));

        OpenAddContactCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(AddEditContactPage)));

        OpenAboutCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(AboutPage)));
    }
}