using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Internet_Shop.Models
{
    public class ProductRepository
    {
        private readonly InternetShopContext _context;

        public ProductRepository(InternetShopContext context) 
        {
            _context = context;
        }

        //private ProductModel ConvertToModel(Product product)
        //{
        //    if (product == null) return null;
        //    var category = _context.Categories.SingleOrDefault(c => c.Id == product.IdCategory);
        //    string categoryName = category.NameCategory; // Получаем имя категории

        //    return new ProductModel
        //    {
        //        Id = product.Id,
        //        Brand = product.Brand, // Обратите внимание, что здесь используется Brend вместо Brand
        //        Model = product.Model,
        //        Price = product.Price,
        //        Description = product.Description,
        //        Category = categoryName, // Можно добавить логику для получения категории из баз данных, если нужно
        //    Image = product.Image
        //    };
        //}

        public List<ProductModel> GetAll()
        {
            return _context.Products
                .Select(product => new ProductModel
                {
                    Id = product.Id,
                    Brand = product.Brand,
                    Model = product.Model,
                    Price = product.Price,
                    Description = product.Description,
                    Category = _context.Categories
                .Where(c => c.Id == product.IdCategory)
                .Select(c => c.NameCategory)
                .FirstOrDefault(), // Получаем имя категории непосредственно
                    Image = product.Image
                }).ToList();

        }

        public ProductModel GetById(int id)
        {
            var product = _context.Products
                .SingleOrDefault(p => p.Id == id);

            if (product == null) return null; // Если продукт не найден, возвращаем null

            // Преобразуем product в ProductModel
            return new ProductModel
            {
                Id = product.Id,
                Brand = product.Brand,
                Model = product.Model,
                Price = product.Price,
                Description = product.Description,
                Category = _context.Categories
                    .Where(c => c.Id == product.IdCategory)
                    .Select(c => c.NameCategory)
                    .FirstOrDefault(), // Получаем имя категории
                Image = product.Image
            };
        }
    }
}
