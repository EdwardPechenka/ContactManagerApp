using Lab3.ViewModels;
using Contact = Lab3.Models.Contact;

namespace Lab3.Views;

public partial class AddContactPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public AddContactPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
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

        var contact = new Contact
        {
            Name = name,
            Phone = phone,
            Email = email,
            Address = address
        };

        await _viewModel.SaveContactAsync(contact);
        await DisplayAlert("Успішно", "Контакт збережено в SQLite!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}