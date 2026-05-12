namespace WebProgrammingProject.Models
{
    /// <summary>
    /// Sınav ile Soru arasındaki çoka-çok (many-to-many) ilişki tablosu.
    /// Composite Primary Key: ExamId + QuestionId
    /// </summary>
    public class ExamQuestion
    {
        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; } = null!;

        public int QuestionId { get; set; }
        public virtual Question Question { get; set; } = null!;
    }
}
