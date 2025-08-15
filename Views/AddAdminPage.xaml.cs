namespace thatsusuapp.Views;
using thatsusuapp.Services;
using thatsusuapp.Models;
using System.Text;

public partial class AddAdminPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public AddAdminPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    private async void OnAddAdminClicked(object sender, EventArgs e)
    {
        var user = new User
        {
            Username = usernameEntry.Text,
            PasswordHash = HashPassword(passwordEntry.Text),
            Role = rolePicker.SelectedItem.ToString()
        };

        await _databaseService.AddAdminAsync(user);
        await DisplayAlert("Success", "User added successfully", "OK");
    }

    private string HashPassword(string password)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }

}
