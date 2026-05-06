using System.Windows;
using System.Windows.Controls;
using OnlineShop.Data;

namespace OnlineShop.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart(); // Загружаем корзину при открытии
        }

        // Показываем товары из корзины
        private void LoadCart()
        {
            var items = CartService.GetItems();

            if (items.Count == 0)
            {
                // Корзина пуста - показываем сообщение
                EmptyLabel.Visibility = Visibility.Visible;
                CartList.Visibility = Visibility.Collapsed;
                TotalLabel.Text = "0 ₽";
            }
            else
            {
                // Есть товары - показываем список
                EmptyLabel.Visibility = Visibility.Collapsed;
                CartList.Visibility = Visibility.Visible;
                CartList.ItemsSource = items;

                // Показываем итоговую сумму
                TotalLabel.Text = $"{CartService.GetTotal():N0} ₽";
            }
        }

        // Удалить товар из корзины
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button.Tag as CartItem;

            CartService.RemoveItem(item);
            LoadCart(); // Обновляем список
        }

        // Кнопка "Назад" - возвращаемся к товарам
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        // Кнопка "Оформить заказ"
        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (CartService.GetItems().Count == 0)
            {
                MessageBox.Show("Корзина пуста! Добавьте товары.",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new CheckoutPage());
        }
    }
}