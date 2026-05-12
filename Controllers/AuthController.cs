using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgrammingProject.Data;
using WebProgrammingProject.Models;
using WebProgrammingProject.Models.Enums;
using WebProgrammingProject.ViewModels;

namespace WebProgrammingProject.Controllers
{
    /// <summary>
    /// Kimlik doğrulama işlemlerini yöneten controller.
    /// Login, Register ve Logout fonksiyonlarını içerir.
    /// </summary>
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Zaten giriş yapmışsa yönlendir
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectByRole();
            }
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kullanıcıyı veritabanından bul
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == model.Username);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                return View(model);
            }

            // Şifreyi doğrula
            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                return View(model);
            }

            // Cookie claim'lerini oluştur
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
            };

            // Giriş yap (Cookie oluştur)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Rol bazlı yönlendirme
            return RedirectByRole(user.Role);
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectByRole();
            }
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Öğretmen kayıt kodu doğrulama (merkezi sabit kullanılır)
            // Sadece doğru kodu bilen kişiler öğretmen olarak kaydolabilir
            if (model.Role == UserRole.Teacher)
            {
                if (string.IsNullOrEmpty(model.TeacherCode) || model.TeacherCode != Helpers.AppConstants.TeacherRegistrationCode)
                {
                    ModelState.AddModelError("TeacherCode", "Geçersiz öğretmen kayıt kodu.");
                    return View(model);
                }
            }

            // Kullanıcı adı kontrolü
            var existingUser = await _context.Users
                .AnyAsync(u => u.Username == model.Username);

            if (existingUser)
            {
                ModelState.AddModelError("Username", "Bu kullanıcı adı zaten kullanılıyor.");
                return View(model);
            }

            // Şifre karmaşıklık kontrolü
            if (string.IsNullOrEmpty(model.Password) || 
                model.Password.Length < 8 || 
                !model.Password.Any(char.IsUpper) || 
                !model.Password.Any(char.IsDigit))
            {
                ModelState.AddModelError("Password", "Daha güçlü bir şifre seçin (En az 8 karakter, büyük harf ve rakam içermelidir).");
                return View(model);
            }

            // Yeni kullanıcı oluştur
            var user = new User
            {
                Username = model.Username,
                Role = model.Role
            };

            // Şifreyi hash'le
            var passwordHasher = new PasswordHasher<User>();
            user.Password = passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Kayıt başarılı! Giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Login));
        }

        // POST: /Auth/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Kullanıcı rolüne göre uygun sayfaya yönlendirir.
        /// </summary>
        private IActionResult RedirectByRole(UserRole? role = null)
        {
            var userRole = role?.ToString() ?? User.FindFirstValue(ClaimTypes.Role);

            if (userRole == UserRole.Teacher.ToString())
            {
                return RedirectToAction("Index", "Teacher");
            }
            return RedirectToAction("Index", "Student");
        }
    }
}
