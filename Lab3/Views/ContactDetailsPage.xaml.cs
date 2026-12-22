using Lab3.ViewModels;
using Contact = Lab3.Models.Contact;

namespace Lab3.Views;

public partial class ContactDetailsPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;
    private readonly int _contactId;
    private Contact? _currentContact;

    public ContactDetailsPage(ContactsViewModel viewModel, int contactId)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _contactId = contactId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _currentContact = await _viewModel.GetContactAsync(_contactId);

        if (_currentContact is null)
        {
            await DisplayAlert("Помилка", "Контакт не знайдено в базі даних.", "OK");
            await Navigation.PopAsync();
            return;
        }

        IdLabel.Text = $"ID запису в SQLite: {_currentContact.Id}";
        NameEntry.Text = _currentContact.Name;
        PhoneEntry.Text = _currentContact.Phone;
        EmailEntry.Text = _currentContact.Email;
        AddressEntry.Text = _currentContact.Address;
    }

    private async void OnSaveChangesClicked(object sender, EventArgs e)
    {
        if (_currentContact is null)
            return;

        string name = NameEntry.Text?.Trim() ?? string.Empty;
        string phone = PhoneEntry.Text?.Trim() ?? string.Empty;
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string address = AddressEntry.Text?.Trim() ?? string.Empty;

        string? error = ContactsViewModel.Validate(name, phone, email);
        if (error is not null)
        {
            await DisplayAlert("Помилка валідації", error, "OK");
            return;
        }

        _currentContact.Name = name;
        _currentContact.Phone = phone;
        _currentContact.Email = email;
        _currentContact.Address = address;

        await _viewModel.SaveContactAsync(_currentContact);
        await DisplayAlert("Успішно", "Зміни збережено!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}