using thatsusuapp.Services;
using thatsusuapp.Views;

namespace thatsusuapp
{
    public partial class App : Application
    {
        private readonly DatabaseService _databaseService;

        public App(IServiceProvider serviceProvider, DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;

            // Check if MainAdmin exists in the database
            var mainAdmin = _databaseService.GetMainAdminAsync().Result;

            if (mainAdmin == null)
            {
                // Navigate to SetAdminPage if MainAdmin doesn't exist
                MainPage = new NavigationPage(new AdminSetupPage(_databaseService));
            }
            else
            {
                // MainPage is LoginPage or your main page for regular navigation
                MainPage = new NavigationPage(new LoginPage(_databaseService, new AuthService(databaseService)));
            }
        }
    }
}
