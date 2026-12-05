using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Data;
using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class CustomerRepository : ICustomerRepository
    {
        private readonly ILogger<CustomerRepository> _logger;

        public CustomerRepository(ILogger<CustomerRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Customer> ReadCustomers()
        {
            _logger.LogInformation("Получение всех клиентов");
            using (DataContext context = new())
            {
                return context.Customers.ToList();
            }
        }

        public Customer ReadCustomerById(int id)
        {
            using (DataContext context = new())
            {
                return context.Customers.FirstOrDefault(c => c.Id == id);
            }
        }

        public void CreateCustomer(Customer customer)
        {
            _logger.LogInformation("Добавление клиента");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(customer));
            using (DataContext context = new())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            _logger.LogInformation("Редактирование клиента");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(customer));
            using (DataContext context = new())
            {
                context.Customers.Update(customer);
                context.SaveChanges();
            }
        }

        public void DeleteCustomer(int id)
        {
            _logger.LogInformation("Удаление клиента");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(id));
            using (DataContext context = new())
            {
                var customer = context.Customers.FirstOrDefault(c => c.Id == id);
                if (customer != null)
                {
                    try
                    {
                        context.Customers.Remove(customer);
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException != null && ex.InnerException.Message.Contains("FK"))
                        {
                            throw new Exception("Невозможно удалить клиента, так как у него есть оформленные аренды. Сначала удалите все его аренды.");
                        }
                        throw;
                    }
                }
            }
        }
    }


}
