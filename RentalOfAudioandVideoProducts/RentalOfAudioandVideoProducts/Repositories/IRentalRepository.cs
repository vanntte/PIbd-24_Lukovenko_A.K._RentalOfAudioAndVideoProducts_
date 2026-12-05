using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories
{
    public interface IRentalRepository
    {
        IEnumerable<Rental> ReadRentals();
        void CreateRental(Rental rental, IEnumerable<RentalItem> items);

    }
}
