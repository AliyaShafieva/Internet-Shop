namespace Internet_Shop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Image { get; set; }

        public override string ToString()
        {
            return $"Идентификатор: {Id}, Бренд: {Brand}, Модель: {Model}, Цена: {Price}, Описание: {Description}, Категория: {Category}, Изображение: {Image}";
        }

        public Product(int id, string brand, string model, int price, string description, string category, string image)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Price = price;
            Description = description;
            Category = category;
            Image = image;
        }
    }

}
