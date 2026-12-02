using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Rental
    {
        public int Id { get; private set; }
        public int CustomerId { get; private set; }
        public int SellerId { get; private set; }
        public DateTime RentalDate { get; private set; }
        public DateTime DateReturnPlan { get; private set; }
        public DateTime? DateReturnFact { get; private set; }
        public string Status { get; private set; } = string.Empty;
        public IEnumerable<RentalItem> RentalItems { get; private set; } = [];
        public static Rental CreateOperation(int id, int customerId, int sellerId, DateTime dateReturnPlan, string status)
        {
            return new Rental
            {
                Id = id,
                CustomerId = customerId,
                SellerId = sellerId,
                RentalDate = DateTime.Now,
                DateReturnPlan = dateReturnPlan,
                DateReturnFact = null,
                Status = status ?? "Active"
            };
        }
    }
}
