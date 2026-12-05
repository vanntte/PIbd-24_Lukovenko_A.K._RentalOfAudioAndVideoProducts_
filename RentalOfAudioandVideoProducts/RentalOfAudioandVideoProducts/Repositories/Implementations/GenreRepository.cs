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
    internal class GenreRepository : IGenreRepository
    {
        private readonly ILogger<GenreRepository> _logger;

        public GenreRepository(ILogger<GenreRepository> logger)
        {
            _logger = logger;
        }

        public void CreateGenre(Genre genre)
        {
            _logger.LogInformation("Добавление жанра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(genre));
            using (DataContext context = new())
            {
                context.Genres.Add(genre);
                context.SaveChanges();
            }
        }
        public void DeleteGenre(int id)
        {
            _logger.LogInformation("Удаление жанра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var genre = context.Genres.FirstOrDefault(g => g.Id == id);
                if (genre != null)
                {
                    try
                    {
                        context.Genres.Remove(genre);
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить жанр, так как к нему привязаны продукты. Сначала удалите все продукты этого жанра.");
                        }
                        throw;
                    }
                }
            }
        }
        public Genre ReadGenreById(int id)
        {
            using (DataContext context = new())
            {
                return context.Genres.FirstOrDefault(g => g.Id == id);

            }
        }

        public IEnumerable<Genre> ReadGenres()
        {
            _logger.LogInformation("Получение всех жанров");
            using (DataContext context = new())
            {
                return context.Genres.ToList();
            }
        }
        public void UpdateGenre(Genre genre)
        {
            _logger.LogInformation("Редактирование жанра");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(genre));
            using (DataContext context = new())
            {
                context.Genres.Update(genre);
                context.SaveChanges();
            }
        }
    }
}
