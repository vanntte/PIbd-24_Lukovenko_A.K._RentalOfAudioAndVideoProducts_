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
        private readonly ILogger<ExcelOperationsReport> _logger;

        public ExcelOperationsReport(IRentalRepository rentalRepo, IRentalItemRepository rentalItemRepo, ILogger<ExcelOperationsReport> logger)
        {
            _rentalRepo = rentalRepo;
            _rentalItemRepo = rentalItemRepo;
            _logger = logger;
        }

        public bool CreateReport(string filePath, DateTime start, DateTime end)
        {
            try
            {
                var rentals = _rentalRepo.ReadRentals()
                    .Where(r => r.RentalDate.Date >= start.Date && r.RentalDate.Date <= end.Date)
                    .ToList();
                var data = new List<string[]> { new[] { "ID Аренды", "Дата", "Сумма", "Кол-во дисков" } };

                foreach (var rental in rentals)
                {
                    var items = _rentalItemRepo.ReadRentalItemsByRental(rental.Id).ToList();
                    decimal totalSum = items.Sum(i => i.Quantity * i.PriceAtRental);
                    int totalQty = items.Sum(i => i.Quantity);
                    data.Add(new[] { rental.Id.ToString(), rental.RentalDate.ToShortDateString(), totalSum.ToString("C"), totalQty.ToString() });
                }

                decimal grandTotal = rentals.Sum(r => _rentalItemRepo.ReadRentalItemsByRental(r.Id).Sum(i => i.Quantity * i.PriceAtRental));
                data.Add(new[] { "Итого", "", grandTotal.ToString("C"), "" });

                new ExcelBuilder(filePath)
                    .AddHeader($"Отчет по арендам за {start:dd.MM.yyyy} - {end:dd.MM.yyyy}", 0, 4)
                    .AddTable(new[] { 15, 15, 15, 15 }, data)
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
