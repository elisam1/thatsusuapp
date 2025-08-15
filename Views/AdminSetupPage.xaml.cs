using thatsusuapp.Services;
using thatsusuapp.Views;
using thatsusuapp.Models;

namespace thatsusuapp.Views
{
    public partial class AdminSetupPage : ContentPage
    {
        private readonly DatabaseService _databaseService;

        public AdminSetupPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        private async void OnSetAdminClicked(object sender, EventArgs e)
        {
            var user = new User
            {
                Username = usernameEntry.Text,
                PasswordHash = HashPassword(passwordEntry.Text),
                Role = "MainAdmin"
            };

            await _databaseService.AddAdminAsync(user);
            await DisplayAlert("Success", "Main Admin set up successfully", "OK");
            // Navigate to the login page
            await Navigation.PushAsync(new LoginPage());
        }
        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
