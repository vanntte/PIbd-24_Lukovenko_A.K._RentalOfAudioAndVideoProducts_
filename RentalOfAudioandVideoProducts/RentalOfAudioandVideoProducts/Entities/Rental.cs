using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Rental
    {
        [Key]
        public int Id { get; private set; }

        [Column("Customer_ID")]
        [ForeignKey("Customer")]
        public int CustomerId { get; private set; }

        [Column("Seller_ID")]
        [ForeignKey("Seller")]
        public int SellerId { get; private set; }

        [Column("RentalDate", TypeName = "timestamp")]
        public DateTime RentalDate { get; private set; }

        [Column("DateReturnPlan", TypeName = "timestamp")]
        public DateTime DateReturnPlan { get; private set; }

        [Column("DateReturnFact", TypeName = "timestamp")]
        public DateTime? DateReturnFact { get; private set; }

        [Column("Status", TypeName = "varchar(20)")]
        public string Status { get; private set; } = string.Empty;

        public Customer Customer { get; internal set; }
        public Seller Seller { get; internal set; }

        public ICollection<RentalItem> RentalItems { get; internal set; } = new List<RentalItem>();

        public Rental() { }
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
