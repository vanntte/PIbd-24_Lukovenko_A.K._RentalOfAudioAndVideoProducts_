using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Data;
using Newtonsoft.Json;
using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{

    internal class ActorRepository : IActorRepository
    {
        private readonly ILogger<ActorRepository> _logger;

        public ActorRepository(ILogger<ActorRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Actor> ReadActors()
        {
            _logger.LogInformation("Получение всех актёров");
            using (DataContext context = new())
            {
                return context.Actors.ToList();
            }
        }

        public Actor ReadActorById(int id)
        {
            using (DataContext context = new())
            {
                return context.Actors.FirstOrDefault(a => a.Id == id);
            }
        }

        public void CreateActor(Actor actor)
        {
            _logger.LogInformation("Добавление актёра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(actor));
            using (DataContext context = new())
            {
                context.Actors.Add(actor);
                context.SaveChanges();
            }
        }

        public void UpdateActor(Actor actor)
        {
            _logger.LogInformation("Редактирование актёра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(actor));
            using (DataContext context = new())
            {
                context.Actors.Update(actor);
                context.SaveChanges();
            }
        }

        public void DeleteActor(int id)
        {
            _logger.LogInformation("Удаление актёра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var actor = context.Actors.FirstOrDefault(a => a.Id == id);
                if (actor != null)
                {
                    try
                    {
                        context.Actors.Remove(actor);
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить актера, так как к нему привязаны продукты. Сначала удалите все продукты этого актера.");
                        }
                        throw;
                    }
                }
            }
        }
    }



}
