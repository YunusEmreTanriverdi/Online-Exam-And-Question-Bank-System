namespace WebProgrammingProject.Helpers
{
    /// <summary>
    /// Uygulama genelinde kullanılan sabit değerleri merkezi olarak yönetir.
    /// Öğretmen kayıt kodu gibi hassas sabitler tek bir yerden kontrol edilir.
    /// </summary>
    public static class AppConstants
    {
        /// <summary>
        /// Öğretmen olarak kaydolmak için gerekli gizli kod.
        /// AuthController.Register ve DbSeeder tarafından kullanılır.
        /// </summary>
        public const string TeacherRegistrationCode = "ADMIN123";
    }
}
