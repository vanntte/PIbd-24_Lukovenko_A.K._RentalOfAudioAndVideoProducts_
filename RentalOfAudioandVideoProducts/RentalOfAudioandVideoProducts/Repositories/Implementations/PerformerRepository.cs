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
    internal class PerformerRepository : IPerformerRepository
    {
        private readonly ILogger<PerformerRepository> _logger;

        public PerformerRepository(ILogger<PerformerRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Performer> ReadPerformers()
        {
            _logger.LogInformation("Получение всех исполнителей");
            using (DataContext context = new())
            {
                return context.Performers.ToList();
            }
        }

        public Performer ReadPerformerById(int id)
        {
            using (DataContext context = new())
            {
                return context.Performers.FirstOrDefault(p => p.Id == id);
            }
        }

        public void CreatePerformer(Performer performer)
        {
            _logger.LogInformation("Добавление исполнителя");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(performer));
            using (DataContext context = new())
            {
                context.Performers.Add(performer);
                context.SaveChanges();
            }
        }

        public void UpdatePerformer(Performer performer)
        {
            _logger.LogInformation("Редактирование исполнителя");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(performer));
            using (DataContext context = new())
            {
                context.Performers.Update(performer);
                context.SaveChanges();
            }
        }

        public void DeletePerformer(int id)
        {
            _logger.LogInformation("Удаление исполнителя");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var performer = context.Performers.FirstOrDefault(p => p.Id == id);
                if (performer != null)
                {
                    try
                    {
                        context.Performers.Remove(performer);
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить исполнителя, так как к нему привязаны продукты. Сначала удалите все продукты этого иисполнителя.");
                        }
                        throw;
                    }
                }
            }
        }
    }


}
