using Lab2.ViewModels;

namespace Lab2.Views;

public partial class AddEditContactPage : ContentPage
{
    public AddEditContactPage(AddEditContactViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}