using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories
{
    public interface IActorRepository
    {
        IEnumerable<Actor> ReadActors();
        Actor ReadActorById(int id);
        void CreateActor(Actor actor);
        void UpdateActor(Actor actor);
        void DeleteActor(int id);
    }

}
