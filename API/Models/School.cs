using FirstApiCS.Models;
using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class School
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // Exemple : SCH-0001

        [Required, MaxLength(200)]
        public string Name { get; set; } = default!;

        [MaxLength(60)]
        public string? Type { get; set; } // Public, Privé, Université

        public int? EstablishedYear { get; set; }
        public bool IsActive { get; set; } = true;

        // Relations
        public int CityId { get; set; }
        public City City { get; set; } = default!;

        public ICollection<Department> Departments { get; set; } = new List<Department>();
        public ICollection<Salle> Salles { get; set; } = new List<Salle>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }

}
