using System.Collections.ObjectModel;
using System.Windows.Input;
using Lab2.Models;
using Lab2.Services;
using Lab2.Views;

namespace Lab2.ViewModels;

public class ContactsViewModel : BaseViewModel
{
    private readonly ContactService _service;

    public ObservableCollection<ContactItem> Contacts => _service.Contacts;

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    public ContactsViewModel(ContactService service)
    {
        _service = service;

        AddCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(AddEditContactPage)));

        EditCommand = new Command<ContactItem>(async contact =>
        {
            if (contact is null)
                return;
            await Shell.Current.GoToAsync($"{nameof(AddEditContactPage)}?id={contact.Id}");
        });

        DeleteCommand = new Command<ContactItem>(async contact => await DeleteContactAsync(contact));
    }

    private async Task DeleteContactAsync(ContactItem? contact)
    {
        if (contact is null)
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Підтвердження",
            $"Видалити контакт «{contact.Name}»?",
            "Так",
            "Ні");

        if (confirm)
            _service.RemoveContact(contact);
    }
}