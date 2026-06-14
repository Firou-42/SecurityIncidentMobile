using SecurityIncidentMobile.Views;

namespace SecurityIncidentMobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            CheckSessionAndNavigate();
        }

        private void CheckSessionAndNavigate()
        {
            string savedLogin = Preferences.Default.Get("LastUserLogin", string.Empty);
            string savedFullName = Preferences.Default.Get("LastUserFullName", string.Empty);
            string lastSessionTime = Preferences.Default.Get("LastSessionTime", string.Empty);

            bool sessionValid = false;

            if (!string.IsNullOrEmpty(savedLogin) && !string.IsNullOrEmpty(lastSessionTime))
            {
                if (DateTime.TryParse(lastSessionTime, out var lastTime))
                {
                    var hoursPassed = (DateTime.Now - lastTime).TotalHours;
                    if (hoursPassed < 24)
                    {
                        sessionValid = true;
                    }
                    else
                    {
                        Preferences.Default.Remove("LastUserLogin");
                        Preferences.Default.Remove("LastUserFullName");
                        Preferences.Default.Remove("LastSessionTime");
                    }
                }
            }

            if (sessionValid)
            {
                MainPage = new NavigationPage(new MainPage(savedLogin, savedFullName));
            }
            else
            {
                MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}