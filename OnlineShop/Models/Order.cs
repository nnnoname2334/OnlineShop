using System;
using System.Collections.Generic;

namespace OnlineShop.Models
{
    // Это класс-заказ. Хранит данные покупателя
    public class Order
    {
        public int Id { get; set; }
        public string FullName { get; set; }   // ФИО покупателя
        public string Email { get; set; }      // Почта
        public string Address { get; set; }    // Адрес доставки
        public decimal TotalPrice { get; set; } // Итоговая сумма
        public DateTime CreatedAt { get; set; } // Дата заказа

        // Один заказ содержит много товаров
        public virtual List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}