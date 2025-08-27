using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; } // Store hashed passwords!
        public string? Role { get; set; } // e.g., "Admin", "User", "Guest"
    }
}
