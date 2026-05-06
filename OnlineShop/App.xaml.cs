using System.Data.Entity;
using System.Windows;
using OnlineShop.Data;

namespace OnlineShop
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Говорим EF: при первом запуске создай БД и заполни товарами
            Database.SetInitializer(new DbInitializer());

            // Проверяем подключение к БД сразу при старте
            using (var db = new AppDbContext())
            {
                db.Database.Initialize(force: false);
            }
        }
    }
}