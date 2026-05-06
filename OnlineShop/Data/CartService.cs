using System.Collections.Generic;
using System.Linq;
using OnlineShop.Models;

namespace OnlineShop.Data
{
    // CartService - это наша корзина покупок
    // static означает что она одна на всё приложение
    // и данные не теряются при переходе между страницами
    public static class CartService
    {
        // Список товаров в корзине
        private static List<CartItem> _items = new List<CartItem>();

        // Получить все товары из корзины
        public static List<CartItem> GetItems() => _items;

        // Добавить товар в корзину
        public static void AddItem(Product product)
        {
            // Проверяем, есть ли уже такой товар в корзине
            var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existing != null)
            {
                // Если есть - просто увеличиваем количество
                existing.Quantity++;
            }
            else
            {
                // Если нет - добавляем новый
                _items.Add(new CartItem { Product = product, Quantity = 1 });
            }
        }

        // Удалить товар из корзины
        public static void RemoveItem(CartItem item)
        {
            _items.Remove(item);
        }

        // Получить общую сумму
        public static decimal GetTotal()
        {
            decimal total = 0;
            foreach (var item in _items)
                total += item.Product.Price * item.Quantity;
            return total;
        }

        // Очистить корзину (после оформления заказа)
        public static void Clear()
        {
            _items.Clear();
        }
    }

    // Один элемент корзины = товар + количество
    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        // Меняем => на get { } - это исправляет ошибку привязки WPF
        public decimal TotalPrice
        {
            get { return Product.Price * Quantity; }
        }
    }
}