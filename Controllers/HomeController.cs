using AdminDashboard_UI.Models;
using AdminDashboard_UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity; // 🔐 Password hashing

namespace AdminDashboard_UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Users> _passwordHasher;

        // Dependency Injection
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Users>();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Registration()
        {
            return View();
        }

        public IActionResult PasswordIncorrect()
        {
            return View();
        }

        public IActionResult UserNotFound()
        {
            return View();
        }

        public IActionResult ExistingResultFound()
        {
            return View();
        }

        // ================= REGISTER USER =================
        [HttpPost]
        public IActionResult RegisterUser(RegisterUserVM model)
        {
            // STEP 1: Server-side validation
            if (!ModelState.IsValid)
            {
                return View("Registration", model);
            }

            // STEP 2: Check existing user
            var existingUser = _context.Users
                .FirstOrDefault(x => x.Name == model.Username);

            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View("Registration", model);
            }

            // STEP 3: Hash password (Identity way)
            string hashedPassword = _passwordHasher.HashPassword(null, model.Password);

            // STEP 4: Create User
            var user = new Users
            {
                Name = model.Username,
                Email = model.Email,
                Password = hashedPassword, // 🔐 hashed
                Role = "User"
            };

            // STEP 5: Save to DB
            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        // ==================================================

        // ================= LOGIN USER ====================
        [HttpPost]
        public IActionResult Login(LoginUserVM model)
        {
            // STEP 1: Validate input
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // STEP 2: Find user by username
            var user = _context.Users.FirstOrDefault(x => x.Name == model.Username);
            if (user == null)
            {
                return RedirectToAction("UserNotFound");
            }

            // STEP 3: Verify hashed password
            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return RedirectToAction("PasswordIncorrect");
            }

            // STEP 4: Store User Info in Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Name);

            return RedirectToAction("Dashboard");
        }
        // ==================================================

        // ================= DASHBOARD ====================
        public IActionResult Dashboard()
        {
            // 🔹 Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Index"); // Not logged in
            }

            // 🔹 Get only products for logged-in user
            var products = _context.Products
                                   .Where(p => p.UserId == userId.Value)
                                   .ToList();

            // 🔹 Optional: show username in view
            ViewBag.Username = HttpContext.Session.GetString("Username");

            return View(products);
        }
        // ==================================================




        // ================= LOGOUT ====================
        public IActionResult Logout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Redirect to Login page
            return RedirectToAction("Index", "Home");
        }
    }
}
