using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgrammingProject.Data;
using WebProgrammingProject.Models;
using WebProgrammingProject.Models.Enums;
using WebProgrammingProject.ViewModels;

namespace WebProgrammingProject.Controllers
{
    /// <summary>
    /// Öğrenci paneli controller'ı.
    /// Sınav listesi, sınav çözme, sonuç görüntüleme ve inceleme.
    /// </summary>
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Giriş yapmış öğrencinin UserId'sini döndürür.
        /// </summary>
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // GET: /Student
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            // Aktif sınavları listele (en az 1 sorusu olanlar)
            var exams = await _context.Exams
                .Include(e => e.ExamQuestions)
                .Where(e => e.ExamQuestions.Any())
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            // Öğrencinin daha önce girdiği sınavların ID'leri
            var takenExamIds = await _context.ExamResults
                .Where(r => r.UserId == userId)
                .Select(r => r.ExamId)
                .ToListAsync();

            ViewBag.TakenExamIds = takenExamIds;

            // Öğrencinin sonuçlarını da yükle (son sonuçlar için)
            var results = await _context.ExamResults
                .Where(r => r.UserId == userId)
                .Include(r => r.Exam)
                .OrderByDescending(r => r.DateTaken)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentResults = results;

            return View(exams);
        }

        // GET: /Student/TakeExam/5
        [HttpGet]
        public async Task<IActionResult> TakeExam(int id)
        {
            var userId = GetCurrentUserId();

            // Sınavı kontrol et
            var exam = await _context.Exams
                .Include(e => e.ExamQuestions)
                    .ThenInclude(eq => eq.Question)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
            {
                return NotFound();
            }

            // Öğrenci bu sınava daha önce girmiş mi?
            var alreadyTaken = await _context.ExamResults
                .AnyAsync(r => r.UserId == userId && r.ExamId == id);

            if (alreadyTaken)
            {
                TempData["ErrorMessage"] = "Bu sınava zaten girdiniz.";
                return RedirectToAction(nameof(Index));
            }

            // View model oluştur
            var model = new TakeExamViewModel
            {
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                DurationInMinutes = exam.DurationInMinutes,
                Questions = exam.ExamQuestions.Select(eq => new ExamQuestionItem
                {
                    QuestionId = eq.Question.Id,
                    Content = eq.Question.Content,
                    OptionA = eq.Question.OptionA,
                    OptionB = eq.Question.OptionB,
                    OptionC = eq.Question.OptionC,
                    OptionD = eq.Question.OptionD
                }).ToList()
            };

            return View(model);
        }

        // POST: /Student/SubmitExam
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitExam(int ExamId, Dictionary<int, string>? Answers)
        {
            var userId = GetCurrentUserId();

            if (Answers == null)
            {
                Answers = new Dictionary<int, string>();
            }

            // Sınavı yükle
            var exam = await _context.Exams
                .Include(e => e.ExamQuestions)
                    .ThenInclude(eq => eq.Question)
                .FirstOrDefaultAsync(e => e.Id == ExamId);

            if (exam == null)
            {
                return NotFound();
            }

            // Zaten girilmiş mi kontrol et
            var alreadyTaken = await _context.ExamResults
                .AnyAsync(r => r.UserId == userId && r.ExamId == ExamId);

            if (alreadyTaken)
            {
                TempData["ErrorMessage"] = "Bu sınava zaten girdiniz.";
                return RedirectToAction(nameof(Index));
            }

            // Cevapları değerlendir
            int totalQuestions = exam.ExamQuestions.Count;
            int correctAnswers = 0;

            // Doğru/yanlış bilgilerini TempData ile review'a aktar
            var reviewItems = new List<QuestionReviewItem>();
            int questionNumber = 1;

            foreach (var eq in exam.ExamQuestions)
            {
                var question = eq.Question;
                string studentAnswer = "";

                // Öğrencinin bu soruya verdiği cevabı güvenli şekilde ID bazlı al
                if (Answers.TryGetValue(question.Id, out var answer) && !string.IsNullOrEmpty(answer))
                {
                    studentAnswer = answer;
                }

                bool isCorrect = !string.IsNullOrEmpty(studentAnswer) &&
                    studentAnswer.Equals(question.CorrectOption.ToString(), StringComparison.OrdinalIgnoreCase);

                if (isCorrect)
                {
                    correctAnswers++;
                }

                reviewItems.Add(new QuestionReviewItem
                {
                    QuestionNumber = questionNumber++,
                    Content = question.Content,
                    OptionA = question.OptionA,
                    OptionB = question.OptionB,
                    OptionC = question.OptionC,
                    OptionD = question.OptionD,
                    CorrectOption = question.CorrectOption.ToString(),
                    StudentAnswer = studentAnswer,
                    IsCorrect = isCorrect
                });
            }

            // Puanı hesapla
            double scorePercentage = totalQuestions > 0
                ? Math.Round((double)correctAnswers / totalQuestions * 100, 2)
                : 0;

            // Sonucu kaydet
            var result = new ExamResult
            {
                UserId = userId,
                ExamId = ExamId,
                TotalQuestions = totalQuestions,
                CorrectAnswers = correctAnswers,
                ScorePercentage = scorePercentage,
                DateTaken = DateTime.UtcNow
            };

            _context.ExamResults.Add(result);
            await _context.SaveChangesAsync();

            // Review verilerini session/TempData ile aktar (JSON olarak)
            TempData["ReviewItems"] = System.Text.Json.JsonSerializer.Serialize(reviewItems);

            return RedirectToAction(nameof(Result), new { id = result.Id });
        }

        // GET: /Student/Result/5
        [HttpGet]
        public async Task<IActionResult> Result(int id)
        {
            var userId = GetCurrentUserId();

            var result = await _context.ExamResults
                .Include(r => r.Exam)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (result == null)
            {
                return NotFound();
            }

            var model = new ExamResultViewModel
            {
                ResultId = result.Id,
                ExamTitle = result.Exam.Title,
                TotalQuestions = result.TotalQuestions,
                CorrectAnswers = result.CorrectAnswers,
                ScorePercentage = result.ScorePercentage,
                DateTaken = result.DateTaken
            };

            // TempData'dan review bilgilerini al (submit sonrası)
            if (TempData["ReviewItems"] is string reviewJson)
            {
                model.ReviewItems = System.Text.Json.JsonSerializer.Deserialize<List<QuestionReviewItem>>(reviewJson)
                    ?? new List<QuestionReviewItem>();
            }
            else
            {
                // Doğrudan erişim (TempData yoksa) — soruları veritabanından yükle
                var exam = await _context.Exams
                    .Include(e => e.ExamQuestions)
                        .ThenInclude(eq => eq.Question)
                    .FirstOrDefaultAsync(e => e.Id == result.ExamId);

                if (exam != null)
                {
                    int qNum = 1;
                    model.ReviewItems = exam.ExamQuestions.Select(eq => new QuestionReviewItem
                    {
                        QuestionNumber = qNum++,
                        Content = eq.Question.Content,
                        OptionA = eq.Question.OptionA,
                        OptionB = eq.Question.OptionB,
                        OptionC = eq.Question.OptionC,
                        OptionD = eq.Question.OptionD,
                        CorrectOption = eq.Question.CorrectOption.ToString(),
                        StudentAnswer = "—",  // Detay mevcut değil
                        IsCorrect = false      // Bilinmiyor
                    }).ToList();
                }
            }

            return View(model);
        }

        // GET: /Student/MyResults
        public async Task<IActionResult> MyResults()
        {
            var userId = GetCurrentUserId();

            var results = await _context.ExamResults
                .Where(r => r.UserId == userId)
                .Include(r => r.Exam)
                .OrderByDescending(r => r.DateTaken)
                .ToListAsync();

            return View(results);
        }
    }
}
