using System.Windows.Input;

namespace Lab2.ViewModels;

public class AboutViewModel : BaseViewModel
{
    public string ApplicationName => "Менеджер контактів";
    public string ApplicationDescription =>
        "Багатосторінковий застосунок для додавання, перегляду, редагування та видалення контактів на основі архітектурного шаблону MVVM у .NET MAUI.";
    public string ApplicationVersion => "Версія 1.0 (ЛР №2)";
    public string AuthorInfo => "Виконав: Бирька Едуард Максимович, гр. КІУКІ-23-3";

    public ICommand BackCommand { get; }

    public AboutViewModel()
    {
        BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }
}