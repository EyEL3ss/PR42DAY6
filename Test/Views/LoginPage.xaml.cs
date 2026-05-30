using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Test.Models;

namespace Test.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButtonClick(object sender, RoutedEventArgs e)
        {
            using (var context = new Pr42day6secondContext())
            {
                string login = LoginTextBox.Text.Trim();
                string password = PasswordBox.Password.Trim();
                var user = context.Users
                        .Include(u => u.Role)
                        .FirstOrDefault(u => u.Login == login && u.Password == password && u.Role != null);
                if (string.IsNullOrEmpty(login))
                {
                    MessageBox.Show("Введите логин");
                    return;
                }
                else if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите пароль");
                    return;
                }
                else
                {
                    MessageBox.Show($"Вход выполнен успешно, {login}");
                    NavigationService.Navigate(new MainListPage(user));
                }
                }
        }
    }
}
