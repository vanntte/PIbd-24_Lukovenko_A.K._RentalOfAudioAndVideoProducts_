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
    internal class RentalItemRepository : IRentalItemRepository
    {
        private readonly ILogger<RentalItemRepository> _logger;

        public RentalItemRepository(ILogger<RentalItemRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<RentalItem> ReadRentalItems()
        {
            _logger.LogInformation("Получение всех позиций аренды");
            using (DataContext context = new())
            {
                return context.RentalItems.ToList();
            }
        }

        public RentalItem ReadRentalItemById(int id)
        {
            using (DataContext context = new())
            {
                return context.RentalItems.FirstOrDefault(ri => ri.Id == id);
            }
        }

        public IEnumerable<RentalItem> ReadRentalItemsByRental(int rentalId)
        {
            _logger.LogInformation($"Получение позиций для аренды ID={rentalId}");
            using (DataContext context = new())
            {
                return context.RentalItems
                    .Where(ri => ri.RentalId == rentalId)
                    .ToList();
            }
        }

        public void CreateRentalItem(RentalItem item)
        {
            _logger.LogInformation("Добавление позиции аренды");
            using (DataContext context = new())
            {
                context.RentalItems.Add(item);
                context.SaveChanges();
            }
        }

        public void UpdateRentalItem(RentalItem item)
        {
            _logger.LogInformation("Редактирование позиции аренды");
            using (DataContext context = new())
            {
                context.RentalItems.Update(item);
                context.SaveChanges();
            }
        }

        public void DeleteRentalItem(int id)
        {
            _logger.LogInformation("Удаление позиции аренды");
            using (DataContext context = new())
            {
                var item = context.RentalItems.FirstOrDefault(ri => ri.Id == id);
                if (item != null)
                {
                    context.RentalItems.Remove(item);
                    context.SaveChanges();
                }
            }
        }
    }
}
