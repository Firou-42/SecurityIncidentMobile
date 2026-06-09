using SecurityIncidentMobile.Services;

namespace SecurityIncidentMobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseService _service = new();

    public LoginPage() => InitializeComponent();

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // 1. Получаем введенные данные
        string login = UserEntry.Text?.Trim().ToLower() ?? string.Empty;
        string password = PassEntry.Text ?? string.Empty;

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Ошибка", "Введите логин и пароль", "ОК");
            return;
        }

        try
        {
            // 2. Ищем пользователя в Firebase через сервис
            var user = await _service.GetUserAsync(login);

            // 3. Проверяем наличие пользователя и совпадение пароля
            if (user != null && user.Password == password)
            {
                // Успешный вход
                Preferences.Default.Set("LastUserLogin", login);
                await Navigation.PushModalAsync(new NavigationPage(new MainPage(login)));
            }
            else
            {
                // Неверные данные
                await DisplayAlert("Ошибка", "Неверный логин или пароль", "ОК");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка сети", "Не удалось подключиться к серверу. Проверьте интернет.", "ОК");
        }
    }
}