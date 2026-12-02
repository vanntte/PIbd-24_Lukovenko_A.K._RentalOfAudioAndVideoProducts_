using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Customer
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public DateTime RegistrationDate { get; private set; }
        public DateTime? LastRentalDate { get; private set; }
        public int TotalRentalCount { get; private set; }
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
