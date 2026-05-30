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
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Test.Models;

namespace Test.Views
{
    /// <summary>
    /// Логика взаимодействия для MainListPage.xaml
    /// </summary>
    public partial class MainListPage : Page
    {
        public Pr42day6secondContext db = DBService.Instance.Context;
        public ObservableCollection<Product> productlist  { get; set;} = new();
        private User? currentuser;
        private Product? selectedproduct;
        public MainListPage(User? user)
        {
            InitializeComponent();
            GetAll();
            currentuser = user;
            DataContext = this;
            AuthUserTextBlock.Text = currentuser.Name;
            string role = currentuser.Role.Role1 ?? "";
            if (role == "Администратор")
            {
                AdminPanel.Visibility = Visibility.Collapsed;
            }
            if (role == "Менеджер")
            {
                AdminPanel.Visibility = Visibility.Collapsed;
            }
            if (role == "Пользователь")
            {
                AdminPanel.Visibility = Visibility.Hidden;
            }
        }
        public void GetAll()
        {
            var products = db.Products
                .Include(p => p.Name)
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .ToList();
            foreach (var product in products)
                productlist.Add(product);  
 
        }

        private void BackButton(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddOrEditButton(object sender, RoutedEventArgs e)
        {

        }
    }
}
