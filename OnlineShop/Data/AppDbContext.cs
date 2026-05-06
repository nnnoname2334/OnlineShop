using OnlineShop.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace OnlineShop.Data
{
    // DbContext - это "мост" между программой и базой данных
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("name=OnlineShopDB")  // Имя строки подключения из App.config
        {
        }

        // Каждый DbSet = одна таблица в БД
        public DbSet<Product> Products { get; set; }     // Таблица товаров
        public DbSet<Order> Orders { get; set; }         // Таблица заказов
        public DbSet<OrderItem> OrderItems { get; set; } // Таблица товаров в заказе
    }
}