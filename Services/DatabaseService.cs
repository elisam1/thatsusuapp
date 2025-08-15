using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using thatsusuapp.Models;

namespace thatsusuapp.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "cooperative.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<User>().Wait();
            _database.CreateTableAsync<Payment>().Wait();
        }

        // CRUD operations for Users
        // Check if MainAdmin already exists
        public async Task<User> GetMainAdminAsync()
        {
            return await _database.Table<User>().Where(u => u.Role == "MainAdmin").FirstOrDefaultAsync();
        }

        public Task<int> AddAdminAsync(User user)
        {
            return _database.InsertAsync(user);
        }

        public Task<User> GetUserAsync(int id)
        {
            return _database.Table<User>().Where(u => u.UserID == id).FirstOrDefaultAsync();
        }

        public Task<List<User>> GetUsersAsync()
        {
            return _database.Table<User>().ToListAsync();
        }

        // Get User by Username
        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _database.Table<User>().Where(u => u.Username == username).FirstOrDefaultAsync();
        }

        // Add additional methods as needed
    }
}
