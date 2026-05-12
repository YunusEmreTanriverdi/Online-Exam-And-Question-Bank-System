using System.ComponentModel.DataAnnotations;

namespace WebProgrammingProject.Models
{
    /// <summary>
    /// Bir sınavı temsil eder.
    /// </summary>
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Sınav başlığı zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sınav süresi zorunludur.")]
        [Range(1, 300, ErrorMessage = "Süre 1 ile 300 dakika arasında olmalıdır.")]
        public int DurationInMinutes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
        public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    }
}
