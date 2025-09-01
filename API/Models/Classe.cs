using API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstApiCS.Models
{
    public class ClassLevel
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // CLS-001

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!; // Exemple: "Licence 1 Informatique"
        public int Year { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = default!;

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
