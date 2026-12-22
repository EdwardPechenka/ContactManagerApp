using Lab4.Models;
using Lab4.ViewModels;

namespace Lab4.Views;

public partial class AddContactPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public AddContactPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? string.Empty;
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string phone = PhoneEntry.Text?.Trim() ?? string.Empty;

        string? error = ContactsViewModel.Validate(name, email, phone);
        if (error is not null)
        {
            await DisplayAlert("Помилка валідації", error, "OK");
            return;
        }

        var contact = new ContactUser
        {
            Name = name,
            Username = UsernameEntry.Text?.Trim() ?? string.Empty,
            Email = email,
            Phone = phone,
            Website = WebsiteEntry.Text?.Trim() ?? string.Empty,
            Address = new AddressInfo { City = CityEntry.Text?.Trim() ?? string.Empty },
            Company = new CompanyInfo { Name = CompanyEntry.Text?.Trim() ?? string.Empty }
        };

        SetBusy(true);
        var result = await _viewModel.CreateContactAsync(contact);
        SetBusy(false);

        if (result is not null)
        {
            await DisplayAlert(
                "Успішно",
                $"POST {result.Endpoint}\nСтатус: {result.StatusText}\nОтриманий ID: {result.Data.Id}",
                "OK");
            await Navigation.PopAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void SetBusy(bool busy)
    {
        BusyIndicator.IsRunning = busy;
        BusyIndicator.IsVisible = busy;
        CreateButton.IsEnabled = !busy;
    }
}