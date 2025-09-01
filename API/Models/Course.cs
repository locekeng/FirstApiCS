using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // CRS-001

        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        public int Credits { get; set; }

        public int ClassLevelId { get; set; }
        public ClassLevel ClassLevel { get; set; } = default!;

        public ICollection<CourseSchedule> Schedules { get; set; } = new List<CourseSchedule>();
    }
}
