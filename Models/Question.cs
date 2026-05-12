using System.ComponentModel.DataAnnotations;
using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.Models
{
    /// <summary>
    /// Soru Bankasındaki bir soruyu temsil eder.
    /// </summary>
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru metni zorunludur.")]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "A şıkkı zorunludur.")]
        [StringLength(500)]
        public string OptionA { get; set; } = string.Empty;

        [Required(ErrorMessage = "B şıkkı zorunludur.")]
        [StringLength(500)]
        public string OptionB { get; set; } = string.Empty;

        [Required(ErrorMessage = "C şıkkı zorunludur.")]
        [StringLength(500)]
        public string OptionC { get; set; } = string.Empty;

        [Required(ErrorMessage = "D şıkkı zorunludur.")]
        [StringLength(500)]
        public string OptionD { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğru şık seçimi zorunludur.")]
        public OptionLetter CorrectOption { get; set; }

        [Required(ErrorMessage = "Kategori zorunludur.")]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        // Navigation property: Bu sorunun dahil olduğu sınavlar
        public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    }
}
