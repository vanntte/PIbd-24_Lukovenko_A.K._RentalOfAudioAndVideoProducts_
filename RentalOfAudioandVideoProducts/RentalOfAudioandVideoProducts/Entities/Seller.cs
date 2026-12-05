using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Seller
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public static Seller CreateEntity(int id, string name)
        {
            return new Seller
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
