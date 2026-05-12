using System.ComponentModel.DataAnnotations;
using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.Models
{
    /// <summary>
    /// Sistemdeki kullanıcıyı temsil eder (Öğrenci veya Öğretmen).
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter arasında olmalıdır.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(256)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        // Navigation property: Kullanıcının sınav sonuçları
        public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    }
}
