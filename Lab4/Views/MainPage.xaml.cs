using Lab4.Models;
using Lab4.ViewModels;

namespace Lab4.Views;

public partial class MainPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;
    private bool _isLoaded;

    public MainPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_isLoaded)
        {
            _isLoaded = true;
            await _viewModel.LoadContactsAsync();
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddContactPage(_viewModel));
    }

    private async void OnDetailsClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: ContactUser contact })
            await Navigation.PushAsync(new ContactDetailsPage(_viewModel, contact));
    }
}