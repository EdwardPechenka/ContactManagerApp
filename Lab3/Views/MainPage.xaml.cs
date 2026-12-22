using Microsoft.Maui.Storage;
using Lab3.ViewModels;
using Contact = Lab3.Models.Contact;

namespace Lab3.Views;

public partial class MainPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public MainPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        UpdateGreeting();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadContactsAsync();
    }

    private void UpdateGreeting()
    {
        string userName = Preferences.Get("UserName", "Гість");
        UserLabel.Text = $"Вітаємо, {userName}!";
    }

    private async void OnChangeUserNameClicked(object sender, EventArgs e)
    {
        string current = Preferences.Get("UserName", string.Empty);
        string? result = await DisplayPromptAsync(
            "Профіль користувача",
            "Введіть ваше ім'я (зберігається у Preferences):",
            "Зберегти",
            "Скасувати",
            initialValue: current);

        if (!string.IsNullOrWhiteSpace(result))
        {
            Preferences.Set("UserName", result.Trim());
            UpdateGreeting();
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddContactPage(_viewModel));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Contact contact })
            await Navigation.PushAsync(new ContactDetailsPage(_viewModel, contact.Id));
    }
}