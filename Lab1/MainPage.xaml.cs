namespace Lab1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        CategoryPicker.SelectedIndex = 0;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? string.Empty;
        string phone = PhoneEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
        {
            await DisplayAlert("Помилка валідації", "Введіть коректне ім'я (мінімум 2 символи).", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10 || !phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' '))
        {
            await DisplayAlert("Помилка валідації", "Введіть коректний номер телефону (мінімум 10 символів).", "OK");
            return;
        }

        string category = CategoryPicker.SelectedItem?.ToString() ?? "Не вказано";
        string isFavorite = FavoriteSwitch.IsToggled ? "Так ★" : "Ні";

        ResultLabel.Text = $"Ім'я: {name}\n" +
                           $"Телефон: {phone}\n" +
                           $"Категорія: {category}\n" +
                           $"Обраний контакт: {isFavorite}";

        ResultBorder.IsVisible = true;
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        NameEntry.Text = string.Empty;
        PhoneEntry.Text = string.Empty;
        CategoryPicker.SelectedIndex = 0;
        FavoriteSwitch.IsToggled = false;
        ResultBorder.IsVisible = false;
    }
}