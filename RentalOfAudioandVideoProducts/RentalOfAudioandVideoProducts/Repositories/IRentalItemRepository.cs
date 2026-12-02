using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories
{
    public interface IRentalItemRepository
    {
        IEnumerable<RentalItem> ReadRentalItems();
        IEnumerable<RentalItem> ReadRentalItemsByRental(int rentalId);
        RentalItem ReadRentalItemById(int id);
        void CreateRentalItem(RentalItem item);
        void UpdateRentalItem(RentalItem item);
        void DeleteRentalItem(int id);
    }
}
