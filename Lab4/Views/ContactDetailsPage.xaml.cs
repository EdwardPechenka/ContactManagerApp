using Lab4.Models;
using Lab4.ViewModels;

namespace Lab4.Views;

public partial class ContactDetailsPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;
    private readonly ContactUser _fallbackContact;
    private ContactUser _currentContact;

    public ContactDetailsPage(ContactsViewModel viewModel, ContactUser contact)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _fallbackContact = contact;
        _currentContact = contact;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        SetBusy(true);

        var result = await _viewModel.FetchContactDetailsAsync(_fallbackContact.Id);
        if (result?.Data is not null)
        {
            _currentContact = result.Data;
            MetaLabel.Text = $"ID: {_currentContact.Id} | GET {result.Endpoint} → {result.StatusText}";
        }
        else
        {
            _currentContact = _fallbackContact;
            MetaLabel.Text = $"ID: {_currentContact.Id} | Локальні дані (тестовий запис)";
        }

        FillFields(_currentContact);
        SetBusy(false);
    }

    private void FillFields(ContactUser c)
    {
        NameEntry.Text = c.Name;
        UsernameEntry.Text = c.Username;
        EmailEntry.Text = c.Email;
        PhoneEntry.Text = c.Phone;
        WebsiteEntry.Text = c.Website;
        CityEntry.Text = c.Address?.City ?? string.Empty;
        CompanyEntry.Text = c.Company?.Name ?? string.Empty;
    }

    private async void OnSaveChangesClicked(object sender, EventArgs e)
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

        var updated = new ContactUser
        {
            Id = _currentContact.Id,
            Name = name,
            Username = UsernameEntry.Text?.Trim() ?? string.Empty,
            Email = email,
            Phone = phone,
            Website = WebsiteEntry.Text?.Trim() ?? string.Empty,
            Address = new AddressInfo
            {
                Street = _currentContact.Address?.Street ?? string.Empty,
                City = CityEntry.Text?.Trim() ?? string.Empty
            },
            Company = new CompanyInfo { Name = CompanyEntry.Text?.Trim() ?? string.Empty }
        };

        SetBusy(true);
        var result = await _viewModel.UpdateContactAsync(updated);
        SetBusy(false);

        if (result is not null)
        {
            await DisplayAlert(
                "Успішно",
                $"PUT {result.Endpoint}\nСтатус: {result.StatusText}",
                "OK");
            await Navigation.PopAsync();
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void SetBusy(bool busy)
    {
        BusyIndicator.IsRunning = busy;
        BusyIndicator.IsVisible = busy;
        SaveButton.IsEnabled = !busy;
    }
}