using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using StroyMaterials.Data;

namespace StroyMaterials.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private string HashPassword(string value)
        {
            using (var sha = SHA256.Create())
            {
                return string.Concat(
                    sha.ComputeHash(Encoding.UTF8.GetBytes(value))
                        .Select(x => x.ToString("X2")));
            }
        }

        private void OpenMainWindow(string fullName, string role)
        {
            var window = new MainWindow(fullName, role);
            window.Owner = this;

            Hide();

            window.Closed += (s, e) =>
            {
                PasswordBox.Clear();
                ErrorText.Text = "";
                Show();
                Activate();
            };

            window.Show();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrEmpty(PasswordBox.Password))
            {
                ErrorText.Text = "Введите логин и пароль.";
                return;
            }

            using (var db = new StoreContext())
            {
                var hash = HashPassword(PasswordBox.Password);

                var user = db.Users.FirstOrDefault(x =>
                    x.Login == LoginBox.Text.Trim() &&
                    x.PasswordHash == hash);

                if (user == null)
                {
                    ErrorText.Text = "Неверный логин или пароль.";
                    return;
                }

                OpenMainWindow(user.FullName, user.Role);
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            OpenMainWindow("Гость", "Guest");
        }
    }
}