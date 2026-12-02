using RentalOfAudioandVideoProducts.Entities;
using RentalOfAudioandVideoProducts.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class ProductRepository : IProductRepository
    {
        public void CreateProduct(Product product) { }
        public void DeleteProduct(int id) { }
        public Product ReadProductById(int id) => Product.CreateEntity(0, string.Empty, ProductType.None, MediaFormat.None, 0, 0, 0);
        public IEnumerable<Product> ReadProducts() => [];
        public void UpdateProduct(Product product) { }
    }
}
