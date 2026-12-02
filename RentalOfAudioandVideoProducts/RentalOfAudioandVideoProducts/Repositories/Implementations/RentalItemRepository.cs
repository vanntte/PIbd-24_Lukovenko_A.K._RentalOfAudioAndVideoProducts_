using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class RentalItemRepository : IRentalItemRepository
    {
        public void CreateRentalItem(RentalItem item) { }
        public IEnumerable<RentalItem> ReadRentalItemsByRental(int rentalId) => [];
        public void DeleteRentalItem(int id) { }
        public RentalItem ReadRentalItemById(int id) => RentalItem.CreateElement(0, 0, 0, 0);
        public IEnumerable<RentalItem> ReadRentalItems() => [];
        public void UpdateRentalItem(RentalItem item) { }
    }
}
