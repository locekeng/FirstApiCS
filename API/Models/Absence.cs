using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Absence
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }
        public string? Reason { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;
    }
}
