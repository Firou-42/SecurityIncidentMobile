using SecurityIncidentMobile.Services;

namespace SecurityIncidentMobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseService _service = new();

    public LoginPage() => InitializeComponent();

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string login = UserEntry.Text?.Trim().ToLower() ?? string.Empty;
        string password = PassEntry.Text ?? string.Empty;

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Ошибка", "Введите логин и пароль", "ОК");
            return;
        }

        try
        {
            var user = await _service.GetUserAsync(login);

            if (user != null && user.Password == password)
            {
                if (user.Role != "Specialist")
                {
                    await DisplayAlert("Доступ запрещён",
                        "Мобильное приложение только для специалистов по реагированию", "ОК");
                    return;
                }

                Preferences.Default.Set("LastUserLogin", login);
                Preferences.Default.Set("LastUserFullName", user.FullName);
                Preferences.Default.Set("LastSessionTime", DateTime.Now.ToString("o"));

                await Navigation.PushModalAsync(new NavigationPage(new MainPage(login, user.FullName)));
            }
            else
            {
                await DisplayAlert("Ошибка", "Неверный логин или пароль", "ОК");
            }
        }
        catch
        {
            await DisplayAlert("Ошибка сети", "Не удалось подключиться к серверу. Проверьте интернет.", "ОК");
        }
    }
}