using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thatsusuapp.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // "MainAdmin", "MiniAdmin", or "User"
        public string RestrictedUsers { get; set; } // JSON list of restricted user IDs for mini-admins
    }
}
