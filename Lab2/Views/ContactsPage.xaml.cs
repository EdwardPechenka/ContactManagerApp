using Lab2.ViewModels;

namespace Lab2.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage(ContactsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}