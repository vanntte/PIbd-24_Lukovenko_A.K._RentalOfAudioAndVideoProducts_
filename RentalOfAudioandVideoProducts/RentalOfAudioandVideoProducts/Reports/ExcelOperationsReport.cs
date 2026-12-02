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
        private readonly ILogger<ExcelOperationsReport> _logger;

        public ExcelOperationsReport(IRentalRepository rentalRepo, IRentalItemRepository rentalItemRepo, IProductRepository productRepo, ILogger<ExcelOperationsReport> logger)
        {
            _rentalRepo = rentalRepo;
            _rentalItemRepo = rentalItemRepo;
            _productRepo = productRepo;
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

                var data = new List<string[]> { new[] { "Продукт", "Кол-во аренд", "Сумма" } };

                var groupedData = allItems
                    .GroupBy(item => item.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        ProductName = products.ContainsKey(g.Key) ? products[g.Key] : "Неизвестный",
                        Count = g.Sum(x => x.Quantity),
                        TotalSum = g.Sum(x => x.Quantity * x.PriceAtRental)
                    })
                    .ToList();

                if (productId.HasValue)
                {
                    groupedData = groupedData.Where(x => x.ProductId == productId.Value).ToList();
                }

                foreach (var item in groupedData)
                {
                    data.Add(new[]
                    {
                        item.ProductName,
                        item.Count.ToString(),
                        item.TotalSum.ToString("C")
                    });
                }

                int grandTotalCount = groupedData.Sum(x => x.Count);
                decimal grandTotalSum = groupedData.Sum(x => x.TotalSum);
                data.Add(new[] { "Итого", grandTotalCount.ToString(), grandTotalSum.ToString("C") });

                new ExcelBuilder(filePath)
                    .AddHeader($"Отчет по продуктам за {start:dd.MM.yyyy} - {end:dd.MM.yyyy}", 0, 3)
                    .AddTable(new[] { 30, 15, 15 }, data)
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
