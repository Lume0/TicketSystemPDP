using System.Windows;
using TicketSystem.AdminWpf.Services;

namespace TicketSystem.AdminWpf.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService;

        public LoginWindow()
        {
            InitializeComponent();

            _apiService = new ApiService();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;
            var password = PasswordBox.Password;

            var user = await _apiService.Login(login, password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");

                return;
            }

            MessageBox.Show($"Добро пожаловать, {user.Login}");

            MainWindow mainWindow = new MainWindow();

            mainWindow.Show();

            Close();
        }
    }
}