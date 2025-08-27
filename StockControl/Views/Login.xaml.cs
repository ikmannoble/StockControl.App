using StockControl.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StockControl.Views
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user != null && VerifyPassword(password, user.PasswordHash))
            {
                StatusText.Text = $"Welcome {user.Username}, Role: {user.Role}";
                // Navigate to different windows based on role
                if (user.Role == "Admin")
                {
                    new Starter().Show();
                    this.Close();
                }
                    
                
                else
                   // new UserWindow().Show();

                this.Close();
            }
            else
            {
                StatusText.Text = "Invalid username or password.";
            }
        }

        private bool VerifyPassword(string input, string storedHash)
        {
            // Replace with real hashing logic
            return input == storedHash;
        }
    }
    
}
