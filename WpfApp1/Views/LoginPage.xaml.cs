using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public ObservableCollection<User> users { get; set; } = new();
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Enter(object sender, RoutedEventArgs e)
        {
            using (var db = new Pr42day6Context())
            {
                string login = LoginBox.Text.Trim();
                string password = PasswordBox.Password.Trim();

                var user = db.Users
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (Guest.IsChecked == true)
                {
                    NavigationService.Navigate(new MainPage());
                }
                else if (user != null)
                {
                    MessageBox.Show("Успешный вход");
                    NavigationService.Navigate(new MainPage(user));
                }
                else
                {
                    MessageBox.Show("Неверные данные");
                }
            }
        }
    }
}
