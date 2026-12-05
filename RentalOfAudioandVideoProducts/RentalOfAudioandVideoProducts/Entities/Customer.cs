using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Customer
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [Column("Name", TypeName = "varchar(200)")]
        public string Name { get; private set; } = string.Empty;

        [Required]
        [Column("Phone", TypeName = "varchar(100)")]
        public string Phone { get; private set; } = string.Empty;

        [Column("RegistrationDate", TypeName = "date")]
        public DateTime RegistrationDate { get; private set; }

        [Column("LastRentalDate", TypeName = "timestamp")]
        public DateTime? LastRentalDate { get; private set; }

        [Column("TotalRentalCount")]
        public int TotalRentalCount { get; private set; }

        public Customer() { }
        public static Customer CreateEntity(int id, string name, string phone, DateTime registrationDate, DateTime? lastRentalDate, int totalRentalCount)
        {
            return new Customer
            {
                Id = id,
                Name = name ?? string.Empty,
                Phone = phone ?? string.Empty,
                RegistrationDate = registrationDate,
                LastRentalDate = lastRentalDate,
                TotalRentalCount = totalRentalCount
            };
        }
    }

}
