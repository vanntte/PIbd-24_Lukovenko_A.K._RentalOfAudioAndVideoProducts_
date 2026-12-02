using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class PerformerRepository : IPerformerRepository
    {
        public void CreatePerformer(Performer performer) { }
        public void DeletePerformer(int id) { }
        public Performer ReadPerformerById(int id) => Performer.CreateEntity(0, string.Empty);
        public IEnumerable<Performer> ReadPerformers() => [];
        public void UpdatePerformer(Performer performer) { }
    }

}
