using RentalOfAudioandVideoProducts.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [Column("Title", TypeName = "varchar(200)")]
        public string Title { get; private set; } = string.Empty;

        [Column("Product_type", TypeName = "varchar(50)")]
        public ProductType ProductType { get; private set; }

        [Column("Media_format", TypeName = "varchar(50)")]
        public MediaFormat MediaFormat { get; private set; }

        [Column("Genre_ID")]
        [ForeignKey("Genre")]
        public int GenreId { get; private set; }

        [Column("Rental_price", TypeName = "numeric(19,0)")]
        public decimal RentalPrice { get; private set; }

        [Column("Quantity")]
        public int Quantity { get; private set; }

        public Genre Genre { get; internal set; }
        public ICollection<Performer> Performers { get; internal set; } = new List<Performer>();
        public ICollection<Actor> Actors { get; internal set; } = new List<Actor>();
        public ICollection<RentalItem> RentalItems { get; internal set; } = new List<RentalItem>();
        public Product() { }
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
