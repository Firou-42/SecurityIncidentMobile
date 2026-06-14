using SecurityIncidentMobile.Models;
using SecurityIncidentMobile.ViewModels;
using SecurityIncidentMobile.Views;

namespace SecurityIncidentMobile;

public partial class MainPage : ContentPage
{
    private readonly string _currentUserLogin;
    private readonly string _currentUserFullName;

    public MainPage(string login, string fullName)
    {
        InitializeComponent();
        _currentUserLogin = login;
        _currentUserFullName = fullName;
        BindingContext = new MainViewModel(_currentUserLogin, _currentUserFullName);
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Default.Remove("LastUserLogin");
        Preferences.Default.Remove("LastUserFullName");
        Preferences.Default.Remove("LastSessionTime");
        Application.Current!.MainPage = new NavigationPage(new LoginPage());
    }
}