using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class GenreRepository : IGenreRepository
    {
        public void CreateGenre(Genre genre) { }
        public void DeleteGenre(int id) { }
        public Genre ReadGenreById(int id) => Genre.CreateEntity(0, string.Empty);
        public IEnumerable<Genre> ReadGenres() => [];
        public void UpdateGenre(Genre genre) { }
    }
}
