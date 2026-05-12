using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebProgrammingProject.Models;
using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.Data
{
    /// <summary>
    /// Veritabanına başlangıç verilerini (seed data) ekler.
    /// Uygulama her başladığında veritabanını kontrol eder:
    /// - DB yoksa oluşturur (EnsureCreatedAsync)
    /// - Demo hesaplar (teacher/student) yoksa yeniden oluşturur
    /// - Örnek sorular yoksa ekler
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // 1. Veritabanı ve tüm tabloları oluşturulduğundan emin ol
            //    Eğer şema değiştiyse, eski DB'yi silip yeniden oluşturur
            await context.Database.EnsureCreatedAsync();

            var passwordHasher = new PasswordHasher<User>();

            // 2. Demo öğretmen hesabını kontrol et ve gerekirse oluştur
            await EnsureDemoUser(context, passwordHasher,
                username: "teacher",
                password: "Teacher123!",
                role: UserRole.Teacher);

            // 3. Demo öğrenci hesabını kontrol et ve gerekirse oluştur
            await EnsureDemoUser(context, passwordHasher,
                username: "student",
                password: "Student123!",
                role: UserRole.Student);

            // 4. Örnek soruları kontrol et ve gerekirse oluştur
            if (!await context.Questions.AnyAsync())
            {
                var questions = new List<Question>
                {
                    new Question
                    {
                        Content = "Türkiye'nin başkenti neresidir?",
                        OptionA = "İstanbul",
                        OptionB = "Ankara",
                        OptionC = "İzmir",
                        OptionD = "Bursa",
                        CorrectOption = OptionLetter.B,
                        Category = "Coğrafya"
                    },
                    new Question
                    {
                        Content = "2 + 2 × 3 işleminin sonucu kaçtır?",
                        OptionA = "8",
                        OptionB = "10",
                        OptionC = "12",
                        OptionD = "6",
                        CorrectOption = OptionLetter.A,
                        Category = "Matematik"
                    },
                    new Question
                    {
                        Content = "Suyun kimyasal formülü nedir?",
                        OptionA = "CO2",
                        OptionB = "NaCl",
                        OptionC = "H2O",
                        OptionD = "O2",
                        CorrectOption = OptionLetter.C,
                        Category = "Fen Bilimleri"
                    }
                };

                context.Questions.AddRange(questions);
                await context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Demo kullanıcının veritabanında olup olmadığını kontrol eder.
        /// Yoksa oluşturur, varsa şifresini sıfırlar (her zaman çalışır durumda kalması için).
        /// </summary>
        private static async Task EnsureDemoUser(
            AppDbContext context,
            PasswordHasher<User> passwordHasher,
            string username,
            string password,
            UserRole role)
        {
            var existingUser = await context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (existingUser == null)
            {
                // Kullanıcı yoksa yeni oluştur
                var user = new User
                {
                    Username = username,
                    Role = role
                };
                user.Password = passwordHasher.HashPassword(user, password);

                context.Users.Add(user);
                await context.SaveChangesAsync();
            }
            else
            {
                // Kullanıcı varsa şifresini güncelle (hash uyumsuzlukları için)
                existingUser.Password = passwordHasher.HashPassword(existingUser, password);
                existingUser.Role = role;
                context.Users.Update(existingUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
