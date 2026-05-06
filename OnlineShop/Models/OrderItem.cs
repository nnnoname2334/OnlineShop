namespace OnlineShop.Models
{
    // Это один товар внутри заказа
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }          // К какому заказу относится
        public virtual Order Order { get; set; }  // Ссылка на заказ

        public int ProductId { get; set; }        // Какой товар
        public string ProductName { get; set; }   // Название (сохраняем копию)
        public decimal Price { get; set; }        // Цена на момент заказа
        public int Quantity { get; set; }         // Количество
    }
}