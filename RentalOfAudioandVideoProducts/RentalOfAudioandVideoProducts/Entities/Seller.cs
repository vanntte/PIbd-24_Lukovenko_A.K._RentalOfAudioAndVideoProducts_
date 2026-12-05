using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Seller
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [Column("Name", TypeName = "varchar(200)")]
        public string Name { get; private set; } = string.Empty;
        public Seller() { }
        public static Seller CreateEntity(int id, string name)
        {
            return new Seller
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
