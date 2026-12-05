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
        public void CreateActor(Actor actor) { }
        public void DeleteActor(int id) { }
        public Actor ReadActorById(int id) => Actor.CreateEntity(0, string.Empty);
        public IEnumerable<Actor> ReadActors() => [];
        public void UpdateActor(Actor actor) { }
    }

}
