using API.Models;
using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // DEP-001

        [Required, MaxLength(150)]
        public string Name { get; set; } = default!;

        public int SchoolId { get; set; }
        public School School { get; set; } = default!;

        public ICollection<ClassLevel> ClassLevels { get; set; } = new List<ClassLevel>();
    }
}
