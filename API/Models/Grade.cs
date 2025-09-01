using System.ComponentModel.DataAnnotations;

namespace FirstApiCS.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }
        public double Score { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = default!;

        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;
    }
}
