using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities
{
    public class Genre
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [Column("Name", TypeName = "varchar(100)")]
        public string Name { get; private set; } = string.Empty;
        public Genre() { }
        public static Genre CreateEntity(int id, string name)
        {
            return new Genre
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
