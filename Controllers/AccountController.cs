using Microsoft.AspNetCore.Mvc;
using Final_project.Models;
using Final_project.Services;

namespace Final_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthenticationService _authService;

        public AccountController()
        {
            _authService = new AuthenticationService();
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Index", "Chat");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var result = _authService.Login(email, password);
            if (result.success)
            {
                HttpContext.Session.SetInt32("UserId", result.user.Id);
                HttpContext.Session.SetString("UserEmail", result.user.Email);
                HttpContext.Session.SetString("UserName", result.user.FullName);
                
                var db = new DatabaseHelper();
                var profile = db.GetStudentProfile(result.user.Id);
                if (profile == null || profile.IsProfileComplete == 0)
                {
                    return RedirectToAction("Onboarding");
                }
                
                return RedirectToAction("Index", "Chat");
            }
            
            ViewBag.Error = result.message;
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string fullName, string email, string password)
        {
            var result = _authService.Register(email, fullName, password);
            if (result.success)
            {
                HttpContext.Session.SetInt32("UserId", result.user.Id);
                HttpContext.Session.SetString("UserEmail", result.user.Email);
                HttpContext.Session.SetString("UserName", result.user.FullName);
                return RedirectToAction("Onboarding");
            }
            
            ViewBag.Error = result.message;
            return View();
        }

        [HttpGet]
        public IActionResult Onboarding()
        {
            if (!HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Onboarding(string field, string year, string favSubject, string weakSubject, string learnStyle, string answerStyle)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login");

            var profile = new StudentProfile
            {
                UserId = userId.Value,
                Field = field,
                Year = year,
                FavSubject = favSubject,
                WeakSubject = weakSubject,
                LearnStyle = learnStyle,
                AnswerStyle = answerStyle,
                IsProfileComplete = 1,
                CreatedAt = DateTime.Now
            };

            var db = new DatabaseHelper();
            db.InsertStudentProfile(profile);
            
            return RedirectToAction("Index", "Chat");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
