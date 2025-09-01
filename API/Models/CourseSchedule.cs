using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class CourseSchedule
    {
        [Key]
        public int Id { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = default!;

        public int SalleId { get; set; }
        public Salle Salle { get; set; } = default!;
    }
}
