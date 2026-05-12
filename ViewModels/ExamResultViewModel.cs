using WebProgrammingProject.Models.Enums;

namespace WebProgrammingProject.ViewModels
{
    /// <summary>
    /// Sınav sonucu ve detaylı inceleme (review) view modeli.
    /// </summary>
    public class ExamResultViewModel
    {
        public int ResultId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers => TotalQuestions - CorrectAnswers;
        public double ScorePercentage { get; set; }
        public DateTime DateTaken { get; set; }

        /// <summary>
        /// Her sorunun detaylı doğru/yanlış bilgisi.
        /// </summary>
        public List<QuestionReviewItem> ReviewItems { get; set; } = new();
    }

    /// <summary>
    /// Sınav sonuç ekranında her bir soru için inceleme detayı.
    /// </summary>
    public class QuestionReviewItem
    {
        public int QuestionNumber { get; set; }
        public string Content { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string CorrectOption { get; set; } = string.Empty;
        public string StudentAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
