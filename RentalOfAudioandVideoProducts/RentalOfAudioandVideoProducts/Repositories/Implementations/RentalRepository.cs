using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class RentalRepository : IRentalRepository
    {
        public void CreateRental(Rental rental, IEnumerable<RentalItem> items) { }
        public IEnumerable<Rental> ReadRentals() => [];

    }
}
