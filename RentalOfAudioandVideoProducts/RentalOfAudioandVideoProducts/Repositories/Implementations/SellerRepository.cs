using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Data;
using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class SellerRepository : ISellerRepository
    {
        private readonly ILogger<SellerRepository> _logger;

        public SellerRepository(ILogger<SellerRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Seller> ReadSellers()
        {
            _logger.LogInformation("Получение всех продавцов");
            using (DataContext context = new())
            {
                return context.Sellers.ToList();
            }
        }

        public Seller ReadSellerById(int id)
        {
            using (DataContext context = new())
            {
                return context.Sellers.FirstOrDefault(s => s.Id == id);
            }
        }

        public void CreateSeller(Seller seller)
        {
            _logger.LogInformation("Добавление продавца");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(seller));
            using (DataContext context = new())
            {
                context.Sellers.Add(seller);
                context.SaveChanges();
            }
        }

        public void UpdateSeller(Seller seller)
        {
            _logger.LogInformation("Редактирование продавца");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(seller));
            using (DataContext context = new())
            {
                context.Sellers.Update(seller);
                context.SaveChanges();
            }
        }

        public void DeleteSeller(int id)
        {
            _logger.LogInformation("Удаление продавца");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var seller = context.Sellers.FirstOrDefault(s => s.Id == id);
                if (seller != null)
                {
                    try
                    {
                        context.Sellers.Remove(seller);
                        context.SaveChanges();
                    }
                    catch (Exception ex) 
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить продавца, так как у него есть оформленные аренды. Сначала удалите все его аренды.");
                        }
                        throw;
                    }
                }
            }
        }
    }
}
