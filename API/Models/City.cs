using API.Models;
using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class City
    {
        [Key]
        public int Id { get; set; }  

        [Required, MaxLength(150)]
        public string Name { get; set; } = default!;

        [MaxLength(150)]
        public string? Region { get; set; }

        [MaxLength(100)]
        public string Country { get; set; } = default!;

        public ICollection<School> Schools { get; set; } = new List<School>();
    }

}
