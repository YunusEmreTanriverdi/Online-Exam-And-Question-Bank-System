using WebProgrammingProject.Models;

namespace WebProgrammingProject.ViewModels
{
    /// <summary>
    /// Sınav çözme ekranı view modeli.
    /// Timer ve LocalStorage bilgilerini içerir.
    /// </summary>
    public class TakeExamViewModel
    {
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }

        /// <summary>
        /// Sınavdaki soruların listesi.
        /// </summary>
        public List<ExamQuestionItem> Questions { get; set; } = new();

        /// <summary>
        /// Öğrencinin seçtiği cevaplar (QuestionId -> SelectedOption).
        /// </summary>
        public Dictionary<int, string> Answers { get; set; } = new();
    }

    /// <summary>
    /// Sınav formunda her bir soruyu temsil eder.
    /// </summary>
    public class ExamQuestionItem
    {
        public int QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
    }
}
