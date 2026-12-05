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
    internal class PdfChartReport
    {
        private readonly IRentalItemRepository _rentalItemRepo;
        private readonly IRentalRepository _rentalRepo;
        private readonly IProductRepository _productRepo;
        private readonly ILogger<PdfChartReport> _logger;

        public PdfChartReport(
            IRentalItemRepository rentalItemRepo,
            IRentalRepository rentalRepo,
            IProductRepository productRepo,
            ILogger<PdfChartReport> logger)
        {
            _rentalItemRepo = rentalItemRepo;
            _rentalRepo = rentalRepo;
            _productRepo = productRepo;
            _logger = logger;
        }

        public bool CreateChart(string filePath, DateTime date)
        {
            try
            {
                var rentalsForDate = _rentalRepo.ReadRentals()
                    .Where(r => r.RentalDate.Date == date.Date)
                    .ToList();

                var rentalIds = rentalsForDate.Select(r => r.Id).ToList();

                var allItems = _rentalItemRepo.ReadRentalItems()
                    .Where(item => rentalIds.Contains(item.RentalId))
                    .ToList();

                var products = _productRepo.ReadProducts().ToDictionary(p => p.Id, p => p.Title);

                var chartData = allItems
                    .GroupBy(item => item.ProductId)
                    .Select(g => new
                    {
                        Title = products.ContainsKey(g.Key) ? products[g.Key] : "Неизвестный",
                        Count = g.Sum(x => x.Quantity)
                    })
                    .Select(x => (Caption: x.Title, Value: (double)x.Count))
                    .ToList();

                if (chartData.Count == 0)
                {
                    _logger.LogWarning("Нет данных для построения диаграммы на {date}", date.ToShortDateString());

                    new PdfBuilder(filePath)
                        .AddHeader($"Популярность дисков на {date:dd.MM.yyyy}")
                        .AddParagraph("За выбранную дату аренд не найдено.")
                        .Build();

                    return true;
                }

                new PdfBuilder(filePath)
                    .AddHeader($"Популярность дисков на {date:dd.MM.yyyy}")
                    .AddPieChart("Количество аренд", chartData)
                    .Build();

                _logger.LogInformation("Отчет PDF сформирован");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка создания отчета PDF");
                return false;
            }
        }
    }
}
