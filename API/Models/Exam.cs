using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace FirstApiCS.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // EXM-001

        [Required, MaxLength(150)]
        public string Title { get; set; } = default!;

        public DateTime Date { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = default!;

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
