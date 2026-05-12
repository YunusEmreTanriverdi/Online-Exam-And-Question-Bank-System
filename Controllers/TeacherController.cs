using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgrammingProject.Data;
using WebProgrammingProject.Helpers;
using WebProgrammingProject.Models;
using WebProgrammingProject.Models.Enums;
using WebProgrammingProject.ViewModels;

namespace WebProgrammingProject.Controllers
{
    /// <summary>
    /// Öğretmen paneli controller'ı.
    /// Soru Bankası CRUD işlemleri, Sınav Yönetimi ve Kategori Filtreleme.
    /// </summary>
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Teacher
        public async Task<IActionResult> Index()
        {
            // Dashboard: Özet istatistikler
            ViewBag.QuestionCount = await _context.Questions.CountAsync();
            ViewBag.ExamCount = await _context.Exams.CountAsync();
            ViewBag.StudentCount = await _context.Users.CountAsync(u => u.Role == UserRole.Student);
            ViewBag.ResultCount = await _context.ExamResults.CountAsync();
            return View();
        }

        #region Soru Bankası CRUD İşlemleri

        // GET: /Teacher/Questions?category=Matematik
        /// <summary>
        /// Soru Bankası listesi. Opsiyonel kategori parametresi ile filtreleme yapılabilir.
        /// </summary>
        public async Task<IActionResult> Questions(string? category)
        {
            // Sorgu oluştur
            IQueryable<Question> query = _context.Questions;

            // Kategori filtresi uygula (LINQ Where sorgusu)
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(q => q.Category == category);
            }

            var questions = await query
                .OrderByDescending(q => q.Id)
                .ToListAsync();

            // Filtreleme için ViewBag'e kategori bilgilerini aktar
            ViewBag.Categories = CategoryHelper.Categories;
            ViewBag.SelectedCategory = category;

            return View(questions);
        }

        // GET: /Teacher/CreateQuestion
        [HttpGet]
        public IActionResult CreateQuestion()
        {
            // Kategori listesini ViewBag ile view'a aktar
            ViewBag.Categories = CategoryHelper.Categories;
            return View(new QuestionViewModel());
        }

        // POST: /Teacher/CreateQuestion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuestion(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = CategoryHelper.Categories;
                return View(model);
            }

            var question = new Question
            {
                Content = model.Content,
                OptionA = model.OptionA,
                OptionB = model.OptionB,
                OptionC = model.OptionC,
                OptionD = model.OptionD,
                CorrectOption = model.CorrectOption,
                Category = model.Category
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Soru başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Questions));
        }

        // GET: /Teacher/EditQuestion/5
        [HttpGet]
        public async Task<IActionResult> EditQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var model = new QuestionViewModel
            {
                Id = question.Id,
                Content = question.Content,
                OptionA = question.OptionA,
                OptionB = question.OptionB,
                OptionC = question.OptionC,
                OptionD = question.OptionD,
                CorrectOption = question.CorrectOption,
                Category = question.Category
            };

            // Kategori listesini ViewBag ile view'a aktar
            ViewBag.Categories = CategoryHelper.Categories;
            return View(model);
        }

        // POST: /Teacher/EditQuestion/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditQuestion(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = CategoryHelper.Categories;
                return View(model);
            }

            var question = await _context.Questions.FindAsync(model.Id);
            if (question == null)
            {
                return NotFound();
            }

            question.Content = model.Content;
            question.OptionA = model.OptionA;
            question.OptionB = model.OptionB;
            question.OptionC = model.OptionC;
            question.OptionD = model.OptionD;
            question.CorrectOption = model.CorrectOption;
            question.Category = model.Category;

            _context.Questions.Update(question);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Soru başarıyla güncellendi.";
            return RedirectToAction(nameof(Questions));
        }

        // POST: /Teacher/DeleteQuestion/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Soru başarıyla silindi.";
            return RedirectToAction(nameof(Questions));
        }

        #endregion

        #region Sınav Yönetimi

        // GET: /Teacher/Exams
        public async Task<IActionResult> Exams()
        {
            var exams = await _context.Exams
                .Include(e => e.ExamQuestions)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
            return View(exams);
        }

        // GET: /Teacher/CreateExam?category=Matematik
        /// <summary>
        /// Yeni sınav oluşturma sayfası. Opsiyonel kategori filtresi ile sorular filtrelenebilir.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CreateExam(string? category)
        {
            // Sorgu oluştur
            IQueryable<Question> query = _context.Questions;

            // Kategori filtresi uygula
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(q => q.Category == category);
            }

            var questions = await query.OrderBy(q => q.Category).ToListAsync();

            var model = new CreateExamViewModel
            {
                AvailableQuestions = questions.Select(q => new QuestionSelectItem
                {
                    QuestionId = q.Id,
                    Content = q.Content,
                    Category = q.Category,
                    IsSelected = false
                }).ToList()
            };

            // Filtreleme için ViewBag
            ViewBag.Categories = CategoryHelper.Categories;
            ViewBag.SelectedCategory = category;

            return View(model);
        }

        // POST: /Teacher/CreateExam
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExam(CreateExamViewModel model)
        {
            // Soru seçimi kontrolü
            if (model.SelectedQuestionIds == null || !model.SelectedQuestionIds.Any())
            {
                ModelState.AddModelError("SelectedQuestionIds", "En az bir soru seçmelisiniz.");
            }

            if (!ModelState.IsValid)
            {
                // Formu tekrar doldurmak için soruları yükle
                var questions = await _context.Questions.OrderBy(q => q.Category).ToListAsync();
                model.AvailableQuestions = questions.Select(q => new QuestionSelectItem
                {
                    QuestionId = q.Id,
                    Content = q.Content,
                    Category = q.Category,
                    IsSelected = model.SelectedQuestionIds?.Contains(q.Id) ?? false
                }).ToList();

                ViewBag.Categories = CategoryHelper.Categories;
                return View(model);
            }

            // Yeni sınav oluştur
            var exam = new Exam
            {
                Title = model.Title,
                DurationInMinutes = model.DurationInMinutes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            // Seçilen soruları sınava bağla
            foreach (var questionId in model.SelectedQuestionIds!)
            {
                _context.ExamQuestions.Add(new ExamQuestion
                {
                    ExamId = exam.Id,
                    QuestionId = questionId
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sınav başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Exams));
        }

        // GET: /Teacher/EditExamQuestions/5?category=Matematik
        /// <summary>
        /// Sınav sorularını düzenleme sayfası.
        /// Mevcut sorular checked, diğerleri unchecked olarak gösterilir.
        /// Opsiyonel kategori filtresi desteklenir.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> EditExamQuestions(int id, string? category)
        {
            var exam = await _context.Exams
                .Include(e => e.ExamQuestions)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
            {
                return NotFound();
            }

            // Mevcut sınavdaki soru ID'leri
            var currentQuestionIds = exam.ExamQuestions
                .Select(eq => eq.QuestionId)
                .ToHashSet();

            // Sorgu oluştur (filtreleme)
            IQueryable<Question> query = _context.Questions;
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(q => q.Category == category);
            }

            var allQuestions = await query.OrderBy(q => q.Category).ToListAsync();

            var model = new CreateExamViewModel
            {
                Title = exam.Title,
                DurationInMinutes = exam.DurationInMinutes,
                AvailableQuestions = allQuestions.Select(q => new QuestionSelectItem
                {
                    QuestionId = q.Id,
                    Content = q.Content,
                    Category = q.Category,
                    // Sınavda zaten var olan sorular checked olarak işaretlenir
                    IsSelected = currentQuestionIds.Contains(q.Id)
                }).ToList(),
                SelectedQuestionIds = currentQuestionIds.ToList()
            };

            // Filtreleme ve sınav bilgileri için ViewBag
            ViewBag.Categories = CategoryHelper.Categories;
            ViewBag.SelectedCategory = category;
            ViewBag.ExamId = exam.Id;
            ViewBag.ExamTitle = exam.Title;

            return View(model);
        }

        // POST: /Teacher/EditExamQuestions/5
        /// <summary>
        /// Sınav sorularını günceller.
        /// Eski ExamQuestion kayıtları temizlenip, yeni seçimler kaydedilir.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExamQuestions(int id, CreateExamViewModel model)
        {
            var exam = await _context.Exams
                .Include(e => e.ExamQuestions)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
            {
                return NotFound();
            }

            // Soru seçimi kontrolü
            if (model.SelectedQuestionIds == null || !model.SelectedQuestionIds.Any())
            {
                ModelState.AddModelError("SelectedQuestionIds", "En az bir soru seçmelisiniz.");

                // Hata durumunda formu tekrar doldur
                var allQuestions = await _context.Questions.OrderBy(q => q.Category).ToListAsync();
                model.AvailableQuestions = allQuestions.Select(q => new QuestionSelectItem
                {
                    QuestionId = q.Id,
                    Content = q.Content,
                    Category = q.Category,
                    IsSelected = false
                }).ToList();

                ViewBag.Categories = CategoryHelper.Categories;
                ViewBag.ExamId = exam.Id;
                ViewBag.ExamTitle = exam.Title;
                return View(model);
            }

            // Eski ExamQuestion kayıtlarını sil
            _context.ExamQuestions.RemoveRange(exam.ExamQuestions);

            // Yeni seçimleri ekle
            foreach (var questionId in model.SelectedQuestionIds)
            {
                _context.ExamQuestions.Add(new ExamQuestion
                {
                    ExamId = exam.Id,
                    QuestionId = questionId
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{exam.Title}' sınavının soruları başarıyla güncellendi.";
            return RedirectToAction(nameof(Exams));
        }

        // POST: /Teacher/DeleteExam/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sınav başarıyla silindi.";
            return RedirectToAction(nameof(Exams));
        }

        #endregion

        #region Öğrenci Listesi ve Sınav Sonuçları

        // GET: /Teacher/Students?searchTerm=ahmet
        /// <summary>
        /// Sistemde kayıtlı öğrencileri listeler.
        /// Opsiyonel searchTerm parametresi ile kullanıcı adına göre arama yapılabilir.
        /// </summary>
        public async Task<IActionResult> Students(string? searchTerm)
        {
            // Sadece Student rolündeki kullanıcıları getir
            IQueryable<User> query = _context.Users
                .Where(u => u.Role == UserRole.Student);

            // Arama filtresi uygula (LINQ Where sorgusu)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => u.Username.Contains(searchTerm));
            }

            var students = await query
                .OrderBy(u => u.Username)
                .ToListAsync();

            // Arama terimini ViewBag'e aktar (input kutusunda kalması için)
            ViewBag.SearchTerm = searchTerm;

            return View(students);
        }

        // POST: /Teacher/DeleteStudent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.Student);
                if (student == null)
                {
                    TempData["ErrorMessage"] = "Öğrenci bulunamadı veya silme yetkiniz yok.";
                    return RedirectToAction(nameof(Students));
                }

                // İlişkili sınav sonuçlarını sil (Veritabanı ilişkisel bütünlüğü)
                var results = _context.ExamResults.Where(r => r.UserId == id);
                _context.ExamResults.RemoveRange(results);

                // Kullanıcıyı sil
                _context.Users.Remove(student);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Öğrenci ve tüm ilişkili sınav sonuçları başarıyla silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Öğrenci silinirken bir hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Students));
        }

        // GET: /Teacher/ExamResults?searchTerm=ahmet
        /// <summary>
        /// Tüm sınav sonuçlarını listeler.
        /// Opsiyonel searchTerm parametresi ile öğrenci adına göre arama yapılabilir.
        /// </summary>
        public async Task<IActionResult> ExamResults(string? searchTerm)
        {
            // ExamResults tablosunu User ve Exam ilişkileriyle birlikte getir
            IQueryable<ExamResult> query = _context.ExamResults
                .Include(r => r.User)
                .Include(r => r.Exam);

            // Öğrenci adına göre arama filtresi uygula
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r => r.User.Username.Contains(searchTerm));
            }

            var results = await query
                .OrderByDescending(r => r.DateTaken)
                .ToListAsync();

            // Arama terimini ViewBag'e aktar (input kutusunda kalması için)
            ViewBag.SearchTerm = searchTerm;

            return View(results);
        }

        #endregion
    }
}
