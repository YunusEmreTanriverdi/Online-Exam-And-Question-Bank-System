using System.ComponentModel.DataAnnotations;
using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.ViewModels
{
    /// <summary>
    /// Soru oluşturma/düzenleme view modeli.
    /// </summary>
    public class QuestionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru metni zorunludur.")]
        [Display(Name = "Soru Metni")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "A şıkkı zorunludur.")]
        [Display(Name = "A Şıkkı")]
        public string OptionA { get; set; } = string.Empty;

        [Required(ErrorMessage = "B şıkkı zorunludur.")]
        [Display(Name = "B Şıkkı")]
        public string OptionB { get; set; } = string.Empty;

        [Required(ErrorMessage = "C şıkkı zorunludur.")]
        [Display(Name = "C Şıkkı")]
        public string OptionC { get; set; } = string.Empty;

        [Required(ErrorMessage = "D şıkkı zorunludur.")]
        [Display(Name = "D Şıkkı")]
        public string OptionD { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğru şık seçimi zorunludur.")]
        [Display(Name = "Doğru Şık")]
        public OptionLetter CorrectOption { get; set; }

        [Required(ErrorMessage = "Kategori zorunludur.")]
        [Display(Name = "Kategori")]
        public string Category { get; set; } = string.Empty;
    }
}
