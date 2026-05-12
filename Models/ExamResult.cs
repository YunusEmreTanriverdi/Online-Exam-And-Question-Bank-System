using System.ComponentModel.DataAnnotations;

namespace WebProgrammingProject.Models
{
    /// <summary>
    /// Bir öğrencinin sınav sonucunu temsil eder.
    /// </summary>
    public class ExamResult
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        [Required]
        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; } = null!;

        public int TotalQuestions { get; set; }

        public int CorrectAnswers { get; set; }

        /// <summary>
        /// Yüzdelik puan (0-100 arası).
        /// </summary>
        public double ScorePercentage { get; set; }

        public DateTime DateTaken { get; set; } = DateTime.UtcNow;
    }
}
