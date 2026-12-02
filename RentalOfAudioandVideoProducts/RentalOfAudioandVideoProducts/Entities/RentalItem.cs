using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class RentalItem
    {
        [Key]
        public int Id { get; private set; }

        [Column("RentalID")]
        [ForeignKey("Rental")]
        public int RentalId { get; internal set; }

        [Column("ProductID")]
        [ForeignKey("Product")]
        public int ProductId { get; private set; }

        [Column("Quantity")]
        public int Quantity { get; private set; }

        [Column("PriceAtRental", TypeName = "numeric(19,0)")]
        public decimal PriceAtRental { get; private set; }

        public Rental Rental { get; internal set; }
        public Product Product { get; internal set; }

        public RentalItem() { }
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
