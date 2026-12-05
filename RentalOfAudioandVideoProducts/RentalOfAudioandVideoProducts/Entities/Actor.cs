using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Actor
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [Column("Name", TypeName = "varchar(200)")]
        public string Name { get; private set; } = string.Empty;
        public ICollection<Product> Products { get; internal set; } = new List<Product>();
        public Actor() { }

        public static Actor CreateEntity(int id, string name)
        {
            return new Actor
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
