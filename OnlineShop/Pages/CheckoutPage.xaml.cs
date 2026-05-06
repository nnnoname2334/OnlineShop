using System;
using System.Windows;
using System.Windows.Controls;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Pages
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            LoadOrderSummary(); // Загружаем товары при открытии
        }

        // Показываем товары из корзины и итоговую сумму
        private void LoadOrderSummary()
        {
            OrderItemsList.ItemsSource = CartService.GetItems();
            TotalLabel.Text = $"{CartService.GetTotal():N0} ₽";
        }

        // Кнопка "Назад"
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        // Кнопка "Заказать" - сохраняем в БД
        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем что все поля заполнены
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Введите электронную почту!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Введите адрес доставки!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Сохраняем заказ в БД
            try
            {
                using (var db = new AppDbContext())
                {
                    // Создаём новый заказ
                    var order = new Order
                    {
                        FullName = FullNameBox.Text.Trim(),
                        Email = EmailBox.Text.Trim(),
                        Address = AddressBox.Text.Trim(),
                        TotalPrice = CartService.GetTotal(),
                        CreatedAt = DateTime.Now
                    };

                    // Добавляем каждый товар из корзины в заказ
                    foreach (var cartItem in CartService.GetItems())
                    {
                        order.Items.Add(new OrderItem
                        {
                            ProductId = cartItem.Product.Id,
                            ProductName = cartItem.Product.Name,
                            Price = cartItem.Product.Price,
                            Quantity = cartItem.Quantity
                        });
                    }

                    // Сохраняем в БД
                    db.Orders.Add(order);
                    db.SaveChanges();
                }

                // Очищаем корзину после успешного заказа
                CartService.Clear();

                MessageBox.Show("🎉 Заказ успешно оформлен!\nСпасибо за покупку!",
                               "Заказ оформлен", MessageBoxButton.OK,
                               MessageBoxImage.Information);

                // Возвращаемся на главную страницу
                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа:\n{ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}