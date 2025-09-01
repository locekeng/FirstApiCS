using API.Models;
using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // STF-001

        [Required, MaxLength(150)]
        public string FullName { get; set; } = default!;

        [MaxLength(100)]
        public string Role { get; set; } = default!; // Professeur, Secrétaire, Recteur

        public int SchoolId { get; set; }
        public School School { get; set; } = default!;
    }
}
