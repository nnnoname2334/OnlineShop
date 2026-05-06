using System.Data.Entity;
using OnlineShop.Models;

namespace OnlineShop.Data
{
    // Этот класс запускается при первом создании БД
    // и заполняет её тестовыми товарами
    public class DbInitializer : DropCreateDatabaseIfModelChanges<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {
            // Добавляем тестовые товары
            context.Products.AddRange(new[]
            {
                new Product
                {
                    Name = "Ноутбук Apple MacBook Air",
                    Price = 89990,
                    Description = "13 дюймов, M2, 8GB RAM",
                    ImageUrl = "https://placehold.co/200x200?text=MacBook"
                },
                new Product
                {
                    Name = "Смартфон Samsung Galaxy S24",
                    Price = 64990,
                    Description = "6.2 дюйма, 256GB",
                    ImageUrl = "https://placehold.co/200x200?text=Samsung"
                },
                new Product
                {
                    Name = "Наушники Sony WH-1000XM5",
                    Price = 24990,
                    Description = "Шумоподавление, Bluetooth",
                    ImageUrl = "https://placehold.co/200x200?text=Sony"
                },
                new Product
                {
                    Name = "Планшет iPad Air",
                    Price = 54990,
                    Description = "10.9 дюймов, 64GB, WiFi",
                    ImageUrl = "https://placehold.co/200x200?text=iPad"
                },
                new Product
                {
                    Name = "Умные часы Apple Watch SE",
                    Price = 19990,
                    Description = "GPS, датчик пульса",
                    ImageUrl = "https://placehold.co/200x200?text=Watch"
                },
                new Product
                {
                    Name = "Клавиатура Logitech MX Keys",
                    Price = 8990,
                    Description = "Беспроводная, подсветка",
                    ImageUrl = "https://placehold.co/200x200?text=Keyboard"
                }
            });

            context.SaveChanges(); // Сохраняем в БД
        }
    }
}