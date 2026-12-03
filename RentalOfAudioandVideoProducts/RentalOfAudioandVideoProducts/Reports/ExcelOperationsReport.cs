using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Builders;
using RentalOfAudioandVideoProducts.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Reports
{
    internal class ExcelOperationsReport
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly IRentalItemRepository _rentalItemRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly ISellerRepository _sellerRepo;
        private readonly ILogger<ExcelOperationsReport> _logger;

        public ExcelOperationsReport(IRentalRepository rentalRepo, IRentalItemRepository rentalItemRepo, IProductRepository productRepo,ICustomerRepository customerRepo, ISellerRepository sellerRepo, ILogger<ExcelOperationsReport> logger)
        {
            _rentalRepo = rentalRepo;
            _rentalItemRepo = rentalItemRepo;
            _productRepo = productRepo;
            _customerRepo = customerRepo;
            _sellerRepo = sellerRepo;
            _logger = logger;
        }

        public bool CreateReport(string filePath, DateTime start, DateTime end, int? productId)
        {
            try
            {
                var rentals = _rentalRepo.ReadRentals()
            .Where(r => r.RentalDate.Date >= start.Date && r.RentalDate.Date <= end.Date)
            .ToList();

                var rentalIds = rentals.Select(r => r.Id).ToList();
                var allItems = _rentalItemRepo.ReadRentalItems()
                    .Where(item => rentalIds.Contains(item.RentalId))
                    .ToList();

                var products = _productRepo.ReadProducts().ToDictionary(p => p.Id, p => p.Title);
                var customers = _customerRepo.ReadCustomers().ToDictionary(c => c.Id, c => c.Name);
                var sellers = _sellerRepo.ReadSellers().ToDictionary(s => s.Id, s => s.Name);

                var data = new List<string[]>{ new[] { "Продукт", "Аренда ID", "Покупатель", "Продавец", "Дата выдачи", "Дата возврата", "Цена" } };
                decimal grandTotalSum = 0;

                foreach (var rental in rentals)
                {
                    var items = allItems.Where(i => i.RentalId == rental.Id).ToList();

                    if (productId.HasValue && !items.Any(i => i.ProductId == productId.Value))
                        continue;

                    string customerName = customers.ContainsKey(rental.CustomerId) ? customers[rental.CustomerId] : "Неизвестный";
                    string sellerName = sellers.ContainsKey(rental.SellerId) ? sellers[rental.SellerId] : "Неизвестный";

                    foreach (var item in items)
                    {
                        if (productId.HasValue && item.ProductId != productId.Value)
                            continue;

                        string productName = products.ContainsKey(item.ProductId) ? products[item.ProductId] : "Неизвестный";
                        decimal itemSum = item.Quantity * item.PriceAtRental;
                        grandTotalSum += itemSum; 

                        data.Add(new[]
                        {
                    productName,
                    rental.Id.ToString(),
                    customerName,
                    sellerName,
                    rental.RentalDate.ToString("dd.MM.yyyy"),
                    rental.DateReturnPlan.ToString("dd.MM.yyyy"),
                    itemSum.ToString("C")
                });
                    }
                }

                data.Add(new[] { "Итого", "", "", "", "", "", grandTotalSum.ToString("C") });

                new ExcelBuilder(filePath)
                    .AddHeader($"Детализация аренд за {start:dd.MM.yyyy} - {end:dd.MM.yyyy}", 0, 7)
                    .AddTable(new[] { 25, 10, 20, 20, 15, 15, 15 }, data)
                    .Build();

                _logger.LogInformation("Отчет Excel сформирован");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка создания отчета Excel");
                return false;
            }
        }
    }
}
