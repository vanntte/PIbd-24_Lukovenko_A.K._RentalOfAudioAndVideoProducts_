using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class RentalItem
    {
        public int Id { get; private set; }
        public int RentalId { get; internal set; }
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal PriceAtRental { get; private set; }
        public static RentalItem CreateElement(int id, int productId, int quantity, decimal priceAtRental)
        {
            return new RentalItem
            {
                Id = id,
                ProductId = productId,
                Quantity = quantity,
                PriceAtRental = priceAtRental
            };
        }
    }

}
