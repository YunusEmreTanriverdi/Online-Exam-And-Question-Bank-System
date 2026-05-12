using System.ComponentModel.DataAnnotations;
using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.ViewModels
{
    /// <summary>
    /// Kayıt formu view modeli.
    /// </summary>
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter arasında olmalıdır.")]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol seçimi zorunludur.")]
        [Display(Name = "Rol")]
        public UserRole Role { get; set; }

        /// <summary>
        /// Öğretmen rolü seçildiğinde zorunlu olan gizli kayıt kodu.
        /// Sadece doğru kodu bilenler öğretmen olarak kaydolabilir.
        /// </summary>
        [Display(Name = "Öğretmen Kayıt Kodu")]
        public string? TeacherCode { get; set; }
    }
}
