using System.ComponentModel.DataAnnotations;
using WebProgrammingProject.Models;

namespace WebProgrammingProject.ViewModels
{
    /// <summary>
    /// Sınav oluşturma view modeli.
    /// Soru Bankasından checkbox ile soru seçimini destekler.
    /// </summary>
    public class CreateExamViewModel
    {
        [Required(ErrorMessage = "Sınav başlığı zorunludur.")]
        [Display(Name = "Sınav Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Süre zorunludur.")]
        [Range(1, 300, ErrorMessage = "Süre 1-300 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int DurationInMinutes { get; set; } = 30;

        /// <summary>
        /// Soru Bankasındaki tüm sorular (checkbox listesi için).
        /// </summary>
        public List<QuestionSelectItem> AvailableQuestions { get; set; } = new();

        /// <summary>
        /// Formdan seçilen soru ID'leri.
        /// </summary>
        [Required(ErrorMessage = "En az bir soru seçmelisiniz.")]
        public List<int> SelectedQuestionIds { get; set; } = new();
    }

    /// <summary>
    /// Checkbox listesinde her bir soruyu temsil eder.
    /// </summary>
    public class QuestionSelectItem
    {
        public int QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}
