using SecurityIncidentMobile.Models;
using SecurityIncidentMobile.ViewModels;
using SecurityIncidentMobile.Views;

namespace SecurityIncidentMobile;

public partial class MainPage : ContentPage
{
    private readonly string _currentUser;

    public MainPage(string login)
    {
        InitializeComponent();
        _currentUser = login ?? "Guest";
        BindingContext = new ViewModels.MainViewModel(_currentUser);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Models.Incident incident)
        {
            await Navigation.PushModalAsync(new Views.EditIncidentPage(incident, _currentUser));
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Default.Remove("LastUserLogin");
        Application.Current!.MainPage = new NavigationPage(new Views.LoginPage());
    }
}