using API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstApiCS.Models
{
    public class Salle
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!; // SAL-001

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        public int Capacity { get; set; }
        public bool IsAvailable { get; set; } = true;

        public int SchoolId { get; set; }
        public School School { get; set; } = default!;

        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new List<CourseSchedule>();
    }

}
