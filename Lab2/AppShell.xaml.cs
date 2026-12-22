using Lab2.Views;

namespace Lab2;

public partial class AppShell : Shell
{
    public AppShell(Views.MainPage mainPage)
    {
        InitializeComponent();

        Items.Add(new ShellContent
        {
            Title = "Головна",
            Route = "MainPage",
            Content = mainPage
        });

        Routing.RegisterRoute(nameof(ContactsPage), typeof(ContactsPage));
        Routing.RegisterRoute(nameof(AddEditContactPage), typeof(AddEditContactPage));
        Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
    }
}