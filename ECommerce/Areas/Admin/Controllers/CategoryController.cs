using ECommerce.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var categories = _context.Categories.AsQueryable(); 
            // filter 
            return View(categories.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View( new Category());
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error-Notification"] = "invalid Data";
                return View(category);
            }
            _context.Categories.Add(category);
            _context.SaveChanges();
            //Response.Cookies.Append("Success-Notification", "category Created Successfully "); 
            TempData["Success-Notification"] = "category Created Successfully "; 
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int id )
        {
            var category = _context.Categories.FirstOrDefault(c=>c.Id == id); 
            if(category == null)
            {
                return RedirectToAction("NotFoundPage" , "Home"); 
            }
            return View(category);
        }
        [HttpPost]
        public IActionResult Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index)); 
        }
    }
}
