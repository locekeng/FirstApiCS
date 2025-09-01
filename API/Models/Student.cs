using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Matricule { get; set; } = default!; // STU-0001

        [Required, MaxLength(150)]
        public string FirstName { get; set; } = default!;

        [Required, MaxLength(150)]
        public string LastName { get; set; } = default!;

        public DateTime BirthDate { get; set; }

        public int ClassLevelId { get; set; }
        public ClassLevel ClassLevel { get; set; } = default!;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
