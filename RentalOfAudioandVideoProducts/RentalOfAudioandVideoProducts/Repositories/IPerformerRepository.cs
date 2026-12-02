using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories
{
    public interface IPerformerRepository
    {
        IEnumerable<Performer> ReadPerformers();
        Performer ReadPerformerById(int id);
        void CreatePerformer(Performer performer);
        void UpdatePerformer(Performer performer);
        void DeletePerformer(int id);
    }
}
