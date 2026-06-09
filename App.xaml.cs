using SecurityIncidentMobile.Views;

namespace SecurityIncidentMobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string savedLogin = Preferences.Default.Get("LastUserLogin", string.Empty);

            if (!string.IsNullOrEmpty(savedLogin))
            {
                MainPage = new NavigationPage(new MainPage(savedLogin));
            }
            else
            {
                MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}
