namespace thatsusuapp.Views;
using thatsusuapp.Services;
using thatsusuapp.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;
    private readonly DatabaseService _databaseService;

    public LoginPage(DatabaseService databaseService, AuthService authService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        _authService = authService;

        CheckForMainAdmin();
    }

    private async void CheckForMainAdmin()
    {
        var mainAdmin = await _databaseService.GetMainAdminAsync();
        if (mainAdmin == null)
        {
            // Navigate to SetAdminPage if MainAdmin doesn't exist
            await Navigation.PushAsync(new AdminSetupPage(_databaseService));
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var user = await _authService.AuthenticateUserAsync(usernameEntry.Text, passwordEntry.Text);
        if (user != null)
        {
            if (user.Role == "MainAdmin")
            {
                await Navigation.PushAsync(new AdminDashboardPage());
            }
            else if (user.Role == "MiniAdmin")
            {
                await Navigation.PushAsync(new MiniAdminDashboardPage());
            }
            else
            {
                await DisplayAlert("Error", "Unauthorized role", "OK");
            }
        }
        else
        {
            await DisplayAlert("Error", "Invalid credentials", "OK");
        }
    }
}
