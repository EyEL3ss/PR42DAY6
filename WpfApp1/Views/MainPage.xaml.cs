using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using static System.Collections.Specialized.BitVector32;

namespace WpfApp1.Views
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>  
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        public Pr42day6Context db = DBService.Instance.Context;

        public ObservableCollection<Product> products { get; private set; } = new();

        public ObservableCollection<Boot> boots { get; private set; } = new();

        public ObservableCollection<Category> categories { get; private set; } = new();

        public Product? selected { get; set; } = null;
        private int currentCount;
        public int CurrentCount
        {
            get => currentCount;
            set
            {
                currentCount = value;
                notifyPropertyChanged("CurrentCount");
            }
        }
        private int totalCount;

        public int TotalCount
        {
            get => totalCount;
            set
            {
                totalCount = value;
                notifyPropertyChanged("TotalCount");
            }
        }

        public ObservableCollection<User> users { get; private set; } = new();
        public MainPage(User? user = null)
        {
            products = new ObservableCollection<Product>(DBService.Instance.Context.Products);
            InitializeComponent();
            GetAll();
            CurrentCount = 0;
            TotalCount = DBService.Instance.Context.Products.Count();
            DataContext = this;

            if (user == null)
            {
                AddButton.Visibility = Visibility.Collapsed;
                EditButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                var _users = db.Users
                    .Include(p => p.Role)
                    .ToList();
                users.Clear();
                foreach (var u in _users)
                    users.Add(u);
            }
        }

        public void GetAll()
        {
            var _products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Name)
                .Include(p => p.Supplier)
                .Include(p => p.Manufacturer)
                .Include(p => p.Image)
                .Include(p => p.Unit)
                .ToList();
            products.Clear();
            foreach (var product in _products)
                products.Add(product);
                   
        }

        public int Commit() => db.SaveChanges();

        private void Add(object sender, RoutedEventArgs e)
        {
            
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddOrEditPage(selected));
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (selected != null)
            {
                bool confirm = MessageBox.Show(
                    "Вы действительно хотите удалить выбранную запись?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                    ) == MessageBoxResult.Yes;
                if (confirm)
                {
                    db.Remove<Product>(selected);
                    if (Commit() > 0)
                        if (products.Contains(selected))
                            products.Remove(selected);
                }
                
            }
        }


        private IQueryable<Product> applySearch(IQueryable<Product> query) =>
   query.Where(q => q.Discription.Contains(searchTextBox.Text) ||
       q.Name.Name.Contains(searchTextBox.Text));

        private IQueryable<Product> applySort(IQueryable<Product> query) =>
    sortingComboBox.SelectedIndex switch
    {
        1 => query.OrderBy(service => service.Price),
        2 => query.OrderByDescending(service => service.Price),
        _ => query
    };

        private IQueryable<Product> applyDiscountFilter(IQueryable<Product> query)
        {
            if (filterComboBox.SelectedItem == null)
            {
                return query;
            }

            var filterComboBoxItem = (KeyValuePair<string, Func<IQueryable<Product>, IQueryable<Product>>>)filterComboBox.SelectedItem;
            var filterFunc = filterComboBoxItem.Value;
            return filterFunc(query);
        }
        public Dictionary<string, Func<IQueryable<Product>, IQueryable<Product>>> DiscountFilters { get; set; } =
    new Dictionary<string, Func<IQueryable<Product>, IQueryable<Product>>>
    {
        { "Все записи", q => q },
        { "0% - 5%", q => q.Where(product => product.Discount >= 0 && product.Discount < 0.05) },
        { "5% - 15%", q => q.Where(product => product.Discount >= 0.05 && product.Discount < 0.15) },
        { "15% - 30%", q => q.Where(product => product.Discount >= 0.15 && product.Discount < 0.30) },
        { "30% - 70%", q => q.Where(product => product.Discount >= 0.3 && product.Discount < 0.7) },
        { "70% - 100%", q => q.Where(product => product.Discount >= 0.7 && product.Discount <= 1) }
    };
        private void search(object sender, TextChangedEventArgs e)
        {
            applyFilters();
        }

        private void sort(object sender, SelectionChangedEventArgs e)
        {
            applyFilters();
        }

        private void filter(object sender, SelectionChangedEventArgs e)
        {
            applyFilters();
        }
        private void applyFilters()
        {
            products.Clear();
            // если ничего не введено, то выводим сообщение "Введите поисковый запрос"
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                searchResultLabel.Content = "Введите поисковый запрос";
                searchResultLabel.Visibility = Visibility.Visible;
                CurrentCount = 0;
                return;
            }

            // выполняем поиск подходящих значений
            IQueryable<Product> query = DBService.Instance.Context.Products.AsQueryable();
            query = applyDiscountFilter(query);
            query = applySearch(query);
            query = applySort(query);

            // заполняем коллекцию значениями
            foreach (Product service in query)
            {
                products.Add(service);
            }

            CurrentCount = products.Count;

            // выводим сообщение, если ничего не найдено
            if (CurrentCount == 0)
            {
                searchResultLabel.Content = "По данному запросу ничего не найдено";
                searchResultLabel.Visibility = Visibility.Visible;
            }
            else
            {
                searchResultLabel.Visibility = Visibility.Collapsed;
            }

            TotalCount = DBService.Instance.Context.Products.Count();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void notifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void BackToLogin(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
