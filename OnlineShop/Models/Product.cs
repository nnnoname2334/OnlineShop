namespace OnlineShop.Models
{
    // Это класс-товар. Каждое свойство = столбец в таблице БД
    public class Product
    {
        public int Id { get; set; }           // Уникальный номер товара
        public string Name { get; set; }      // Название товара
        public decimal Price { get; set; }    // Цена
        public string ImageUrl { get; set; }  // Путь к картинке
        public string Description { get; set; } // Описание
    }
}