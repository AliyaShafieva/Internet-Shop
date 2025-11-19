using Microsoft.AspNetCore.Http.Features;
using System.Diagnostics.Metrics;

namespace Internet_Shop.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        
        public int Count;
        public int Sum => Items.Sum(item => item.Product.Price * item.Count);

        public void Add(ProductModel product) 
        {
            var existingItem = Items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Count++; // Увеличиваем количество
            }
            else
            {
                Items.Add(new CartItem { Product = product, Count = 1 });
            }
        }

        public void Delete (int id)
        {

        }

        public void SetCount(int id, int count)
        {

        }

        public void Clear()
        { 
        
        }

    }
}
