using RentalOfAudioandVideoProducts.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public ProductType ProductType { get; private set; }
        public MediaFormat MediaFormat { get; private set; }
        public int GenreId { get; private set; }
        public decimal RentalPrice { get; private set; }
        public int Quantity { get; private set; }
        public static Product CreateEntity(int id, string title, ProductType productType, MediaFormat mediaFormat, int genreId, decimal rentalPrice, int quantity)
        {
            return new Product
            {
                Id = id,
                Title = title ?? string.Empty,
                ProductType = productType,
                MediaFormat = mediaFormat,
                GenreId = genreId,
                RentalPrice = rentalPrice,
                Quantity = quantity
            };
        }
    }
}
