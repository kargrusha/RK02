using System.Linq;
using System.Windows;
using RK02.Models;

namespace RK02
{
    public partial class LoginWindow : Window
    {
        private FakeDatabase _db;

        public LoginWindow()
        {
            InitializeComponent();
            _db = FakeDatabase.GetContext();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = Login.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var moviesWindow = new MoviesWindow(user);
            moviesWindow.Show();
            this.Close();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            var moviesWindow = new MoviesWindow(null);
            moviesWindow.Show();
            this.Close();
        }
    }
}

