namespace WebProgrammingProject.Helpers
{
    /// <summary>
    /// Sistemdeki sabit kategori listesini merkezi olarak yönetir.
    /// Tüm soru oluşturma/düzenleme ve filtreleme işlemlerinde bu liste kullanılır.
    /// </summary>
    public static class CategoryHelper
    {
        /// <summary>
        /// Kullanılabilir soru kategorileri listesi.
        /// </summary>
        public static readonly List<string> Categories = new()
        {
            "Matematik",
            "Fen Bilimleri",
            "Sosyal Bilimler",
            "İngilizce",
            "Türkçe",
            "Coğrafya",
            "Tarih",
            "Bilim"
        };
    }
}
