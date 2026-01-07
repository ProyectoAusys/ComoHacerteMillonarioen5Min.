using PROYECTOBURRITOS.Helpers;

namespace PROYECTOBURRITOS
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            if (SessionManager.IsLogged())
                MainPage = new AppShell();
            else
                MainPage = new NavigationPage(new MainPage());
        }
    }
}
