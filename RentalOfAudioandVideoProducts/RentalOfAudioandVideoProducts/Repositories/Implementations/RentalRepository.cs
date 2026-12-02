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
    internal class RentalRepository : IRentalRepository
    {
        private readonly ILogger<RentalRepository> _logger;

        public RentalRepository(ILogger<RentalRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Rental> ReadRentals()
        {
            _logger.LogInformation("Получение всех аренд");
            using (DataContext context = new())
            {
                return context.Rentals.ToList();
            }
        }

        public void CreateRental(Rental rental, IEnumerable<RentalItem> items)
        {
            _logger.LogInformation("Добавление аренды");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(rental));

            using (DataContext context = new())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    context.Rentals.Add(rental);
                    context.SaveChanges();

                    foreach (var item in items)
                    {
                        item.RentalId = rental.Id;
                        context.RentalItems.Add(item);
                    }

                    context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError(ex, "Ошибка при добавлении аренды");
                    throw;
                }
            }
        }

    }
}
