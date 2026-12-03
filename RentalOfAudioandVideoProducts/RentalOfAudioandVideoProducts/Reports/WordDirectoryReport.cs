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
    internal class WordDirectoryReport
    {
        private readonly IGenreRepository _genreRepo;
        private readonly IPerformerRepository _performerRepo;
        private readonly IActorRepository _actorRepo;
        private readonly ISellerRepository _sellerRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly IProductRepository _productRepo;
        private readonly IRentalItemRepository _rentalItemRepo;
        private readonly ILogger<WordDirectoryReport> _logger;

        public WordDirectoryReport(IGenreRepository genreRepo,
            IPerformerRepository performerRepo,
            IActorRepository actorRepo,
            ISellerRepository sellerRepo,
            ICustomerRepository customerRepo,
            IProductRepository productRepo,
            IRentalItemRepository rentalItemRepo,
            ILogger<WordDirectoryReport> logger)
        {
            _genreRepo = genreRepo;
            _performerRepo = performerRepo;
            _actorRepo = actorRepo;
            _sellerRepo = sellerRepo;
            _customerRepo = customerRepo;
            _productRepo = productRepo;
            _rentalItemRepo = rentalItemRepo;
            _logger = logger;
        }

        public bool CreateDoc(string filePath, bool includeGenres, bool includePerformers,
            bool includeActors, bool includeSellers, bool includeCustomers, bool includeProducts, bool includeRentalItems)
        {
            try
            {
                var builder = new WordBuilder(filePath).AddHeader("Справочники");
                int[] twoCols = { 2000, 7000 };
                int[] threeCols = { 1500, 4000, 3500 };
                int[] fourCols = { 1500, 4500, 1500, 1500 };
                int[] fiveCols = { 1000, 2000, 2000, 2000, 2000 };
                if (includeGenres)
                {
                    var genres = _genreRepo.ReadGenres().ToList();
                    var data = new List<string[]> { new[] { "ID", "Название" } };
                    data.AddRange(genres.Select(g => new[] { g.Id.ToString(), g.Name }));
                    builder.AddHeader("Жанры")
                   .AddParagraph("") 
                   .AddTable(twoCols, data)
                   .AddParagraph("");
                }

                if (includePerformers)
                {
                    var performers = _performerRepo.ReadPerformers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(performers.Select(p => new[] { p.Id.ToString(), p.Name }));
                    builder.AddHeader("Исполнители").AddParagraph("").AddTable(twoCols, data).AddParagraph("");
                }

                if (includeActors)
                {
                    var actors = _actorRepo.ReadActors().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(actors.Select(a => new[] { a.Id.ToString(), a.Name }));
                    builder.AddHeader("Актеры").AddParagraph("").AddTable(twoCols, data).AddParagraph("");
                }

                if (includeSellers)
                {
                    var sellers = _sellerRepo.ReadSellers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(sellers.Select(s => new[] { s.Id.ToString(), s.Name }));
                    builder.AddHeader("Продавцы").AddParagraph("").AddTable(twoCols, data).AddParagraph("");
                }

                if (includeCustomers)
                {
                    var customers = _customerRepo.ReadCustomers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя", "Телефон" } };
                    data.AddRange(customers.Select(c => new[] { c.Id.ToString(), c.Name, c.Phone }));
                    builder.AddHeader("Клиенты").AddParagraph("").AddTable(threeCols, data).AddParagraph("");
                }

                if (includeProducts)
                {
                    var products = _productRepo.ReadProducts().ToList();
                    var data = new List<string[]> { new[] { "ID", "Название", "Цена", "Кол-во" } };
                    data.AddRange(products.Select(p => new[] { p.Id.ToString(), p.Title, p.RentalPrice.ToString("C"), p.Quantity.ToString() }));
                    builder.AddHeader("Продукция").AddParagraph("").AddTable(fourCols, data).AddParagraph("");
                }


                if (includeRentalItems)
                {
                    var rentalItems = _rentalItemRepo.ReadRentalItems().ToList();
                    var data = new List<string[]> { new[] { "ID", "Аренда ID", "Продукт ID", "Кол-во", "Цена" } };
                    data.AddRange(rentalItems.Select(ri => new[]
                    {
                        ri.Id.ToString(),
                        ri.RentalId.ToString(),
                        ri.ProductId.ToString(),
                        ri.Quantity.ToString(),
                        ri.PriceAtRental.ToString("C")
                    }));
                    builder.AddHeader("Позиции аренды").AddParagraph("").AddTable(fiveCols, data);
                }

                builder.Build();
                _logger.LogInformation("Отчет Word сформирован: {path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка создания отчета Word");
                return false;
            }
        }
    }
}
