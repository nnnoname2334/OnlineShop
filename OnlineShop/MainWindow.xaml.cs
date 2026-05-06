using System.Windows;
using OnlineShop.Pages;

namespace OnlineShop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // При запуске сразу открываем страницу с товарами
            MainFrame.Navigate(new ProductsPage());
        }
    }
}