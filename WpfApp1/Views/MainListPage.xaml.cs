using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using WpfApp1.DB;
using WpfApp1.Models;
namespace WpfApp1.Views
{
    /// <summary>
    /// Логика взаимодействия для MainListPage.xaml
    /// </summary>
    public partial class MainListPage : Page
    {
        public TestContext db = DBService.Instance.Context;
        public ObservableCollection<Product> products { get; private set; } = new();
        public ObservableCollection<Supplier> suppliers { get; private set; } = new();
        public ObservableCollection<Manufacturer> manufacturers { get; private set; } = new();
        public ObservableCollection<Unit> units { get; private set; } = new();
        public ObservableCollection<User> users { get; private set; } = new();
        public MainListPage(User? user = null)
        {
            InitializeComponent();
            GetAll();
        }
        public int Commit => db.SaveChanges();

        public void GetAll()
        {
            var _products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.ProductName)
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.Unit)
                .Include(p => p.ImagePath)
                .ToList();
            products.Clear();
            foreach (var product in _products)
                products.Add(product);
        }
        private IQueryable<ProductNameList> applySearch(IQueryable<ProductNameList> query) =>
    query.Where(q => q.ProductName.Contains(searchtextbox.Text) ||
        q.ProductName.Contains(searchtextbox.Text));
        private void BackToLogin(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
