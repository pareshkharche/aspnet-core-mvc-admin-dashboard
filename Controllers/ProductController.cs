using AdminDashboard_UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboard_UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= ADD PRODUCT FORM =================
        public IActionResult AddProduct()
        {
            return View();
        }

        // ================= EDIT PRODUCT FORM =================
        public IActionResult EditProduct(int productid)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Home"); // Not logged in

            var data = _context.Products.FirstOrDefault(p => p.ProductId == productid && p.UserId == userId.Value);
            if (data == null)
                return RedirectToAction("Dashboard", "Home"); // Product not found or not belongs to this user

            return View(data);
        }

        // ================= UPDATE PRODUCT =================
        [HttpPost]
        public IActionResult EditProductItem(string productname, string description, decimal price, string color, int productid)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Home"); // Not logged in

            var data = _context.Products.FirstOrDefault(p => p.ProductId == productid && p.UserId == userId.Value);
            if (data == null)
                return RedirectToAction("Dashboard", "Home"); // Product not found or not belongs to this user

            data.ProductName = productname;
            data.Description = description;
            data.Price = price;
            data.Color = color;

            _context.Products.Update(data);
            _context.SaveChanges();

            return RedirectToAction("Dashboard", "Home");
        }

        // ================= ADD PRODUCT ITEM =================
        [HttpPost]
        public IActionResult AddProductItem(string productname, string description, decimal price, string color)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Home"); // Not logged in

            var newProduct = new Products
            {
                ProductName = productname,
                Description = description,
                Price = price,
                Color = color,
                UserId = userId.Value // 🔥 Link product to logged-in user
            };

            _context.Products.Add(newProduct);
            _context.SaveChanges();

            return RedirectToAction("Dashboard", "Home");
        }

        // ================= DELETE PRODUCT =================
        public IActionResult DeleteProduct(int productid)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Home"); // Not logged in

            var product = _context.Products.FirstOrDefault(p => p.ProductId == productid && p.UserId == userId.Value);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard", "Home");
        }
    }
}
