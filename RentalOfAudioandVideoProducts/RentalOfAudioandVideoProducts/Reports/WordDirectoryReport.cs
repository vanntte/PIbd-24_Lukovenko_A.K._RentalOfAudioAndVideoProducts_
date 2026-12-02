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

                if (includeGenres)
                {
                    var genres = _genreRepo.ReadGenres().ToList();
                    var data = new List<string[]> { new[] { "ID", "Название" } };
                    data.AddRange(genres.Select(g => new[] { g.Id.ToString(), g.Name }));
                    builder.AddParagraph("Жанры").AddTable(new[] { 1000, 5000 }, data);
                }

                if (includePerformers)
                {
                    var performers = _performerRepo.ReadPerformers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(performers.Select(p => new[] { p.Id.ToString(), p.Name }));
                    builder.AddParagraph("Исполнители").AddTable(new[] { 1000, 5000 }, data);
                }

                if (includeActors)
                {
                    var actors = _actorRepo.ReadActors().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(actors.Select(a => new[] { a.Id.ToString(), a.Name }));
                    builder.AddParagraph("Актеры").AddTable(new[] { 1000, 5000 }, data);
                }

                if (includeSellers)
                {
                    var sellers = _sellerRepo.ReadSellers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя" } };
                    data.AddRange(sellers.Select(s => new[] { s.Id.ToString(), s.Name }));
                    builder.AddParagraph("Продавцы").AddTable(new[] { 1000, 5000 }, data);
                }

                if (includeCustomers)
                {
                    var customers = _customerRepo.ReadCustomers().ToList();
                    var data = new List<string[]> { new[] { "ID", "Имя", "Телефон" } };
                    data.AddRange(customers.Select(c => new[] { c.Id.ToString(), c.Name, c.Phone }));
                    builder.AddParagraph("Клиенты").AddTable(new[] { 1000, 3000, 3000 }, data);
                }

                if (includeProducts)
                {
                    var products = _productRepo.ReadProducts().ToList();
                    var data = new List<string[]> { new[] { "ID", "Название", "Цена", "Кол-во" } };
                    data.AddRange(products.Select(p => new[] { p.Id.ToString(), p.Title, p.RentalPrice.ToString("C"), p.Quantity.ToString() }));
                    builder.AddParagraph("Продукция").AddTable(new[] { 1000, 3000, 1500, 1500 }, data);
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
                    builder.AddParagraph("Позиции аренды").AddTable(new[] { 1000, 1500, 1500, 1500, 1500 }, data);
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
