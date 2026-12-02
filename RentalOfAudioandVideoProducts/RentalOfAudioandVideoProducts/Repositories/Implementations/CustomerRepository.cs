using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class CustomerRepository : ICustomerRepository
    {
        public void CreateCustomer(Customer customer) { }
        public void DeleteCustomer(int id) { }
        public Customer ReadCustomerById(int id) => Customer.CreateEntity(0, string.Empty, string.Empty, DateTime.Now, null, 0);
        public IEnumerable<Customer> ReadCustomers() => [];
        public void UpdateCustomer(Customer customer) { }
    }

}
