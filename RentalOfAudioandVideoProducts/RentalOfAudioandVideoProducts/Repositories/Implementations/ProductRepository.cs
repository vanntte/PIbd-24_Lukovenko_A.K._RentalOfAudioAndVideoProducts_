using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Data;
using RentalOfAudioandVideoProducts.Entities;
using RentalOfAudioandVideoProducts.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class ProductRepository : IProductRepository
    {
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(ILogger<ProductRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Product> ReadProducts()
        {
            _logger.LogInformation("Получение всех продуктов");
            using (DataContext context = new())
            {
                return context.Products.ToList();
            }
        }

        public Product ReadProductById(int id)
        {
            using (DataContext context = new())
            {
                return context.Products.FirstOrDefault(p => p.Id == id);
            }
        }

        public void CreateProduct(Product product)
        {
            _logger.LogInformation("Добавление продукта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(product));
            using (DataContext context = new())
            {
                context.Products.Add(product);
                context.SaveChanges();
            }
        }

        public void UpdateProduct(Product product)
        {
            _logger.LogInformation("Редактирование продукта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(product));
            using (DataContext context = new())
            {
                context.Products.Update(product);
                context.SaveChanges();
            }
        }

        public void DeleteProduct(int id)
        {
            _logger.LogInformation("Удаление продукта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var product = context.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    try
                    {
                        context.Products.Remove(product);
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить продукт, так как он используется в арендах. Сначала удалите все аренды с этим продуктом.");
                        }
                        throw;
                    }
                }
            }
        }
    }
}
