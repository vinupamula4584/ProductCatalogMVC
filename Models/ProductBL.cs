using System.Collections.Generic;
using System.Linq;
using ProductCatalogMVC.Models;

namespace ProductCatalogMVC.Models
{
    public class ProductBL
    {
        private List<Product> products;

        public ProductBL()
        {
            products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "iPhone 15",
                    ProductPrice = 1199.99m,
                    ImageUrl = "/images/iphone.jpg",
                    Description = "Latest iPhone with advanced camera."
                },
                new Product
                {
                    Id = 2,
                    ProductName = "AirPods Pro",
                    ProductPrice = 349.99m,
                    ImageUrl = "/images/airpods.jpg",
                    Description = "Wireless noise-cancelling earphones."
                },
                new Product
                {
                    Id = 3,
                    ProductName = "iPad Air",
                    ProductPrice = 899.99m,
                    ImageUrl = "/images/ipad.jpg",
                    Description = "Lightweight tablet for work and play."
                },
                new Product
                {
                    Id = 4,
                    ProductName = "MacBook Air",
                    ProductPrice = 1599.99m,
                    ImageUrl = "/images/macbook.jpg",
                    Description = "Portable laptop with long battery life."
                },
                new Product
                {
                    Id = 5,
                    ProductName = "Apple Watch",
                    ProductPrice = 599.99m,
                    ImageUrl = "/images/watch.jpg",
                    Description = "Smartwatch with fitness tracking."
                }
            };
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
    }
}
