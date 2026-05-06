using OnlineShop.Data;
using OnlineShop.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OnlineShop.Pages
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts(); // Загружаем товары при открытии страницы
        }

        // Загружаем товары из БД
        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                // Берём все товары и показываем в сетке
                ProductsGrid.ItemsSource = db.Products.ToList();
            }
        }

        // Нажали кнопку "В корзину"
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            // Tag содержит объект Product (мы привязали его через Tag="{Binding}")
            var button = sender as Button;
            var product = button.Tag as Product;

            CartService.AddItem(product);

            MessageBox.Show($"✅ «{product.Name}» добавлен в корзину!",
                           "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Нажали кнопку "Корзина"
        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }
    }
}