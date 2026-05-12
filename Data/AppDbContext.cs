using Microsoft.EntityFrameworkCore;
using WebProgrammingProject.Models;

namespace WebProgrammingProject.Data
{
    /// <summary>
    /// Uygulamanın veritabanı bağlamı (Database Context).
    /// Tüm entity'lerin DbSet tanımlamalarını ve ilişki konfigürasyonlarını içerir.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Username alanına unique index ekle
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ExamQuestion: Composite Primary Key (ExamId + QuestionId)
            modelBuilder.Entity<ExamQuestion>()
                .HasKey(eq => new { eq.ExamId, eq.QuestionId });

            // ExamQuestion -> Exam ilişkisi
            modelBuilder.Entity<ExamQuestion>()
                .HasOne(eq => eq.Exam)
                .WithMany(e => e.ExamQuestions)
                .HasForeignKey(eq => eq.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExamQuestion -> Question ilişkisi
            modelBuilder.Entity<ExamQuestion>()
                .HasOne(eq => eq.Question)
                .WithMany(q => q.ExamQuestions)
                .HasForeignKey(eq => eq.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExamResult -> User ilişkisi
            modelBuilder.Entity<ExamResult>()
                .HasOne(er => er.User)
                .WithMany(u => u.ExamResults)
                .HasForeignKey(er => er.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExamResult -> Exam ilişkisi
            modelBuilder.Entity<ExamResult>()
                .HasOne(er => er.Exam)
                .WithMany(e => e.ExamResults)
                .HasForeignKey(er => er.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // Role enum'ı string olarak kaydet
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            // CorrectOption enum'ı string olarak kaydet
            modelBuilder.Entity<Question>()
                .Property(q => q.CorrectOption)
                .HasConversion<string>();
        }
    }
}
