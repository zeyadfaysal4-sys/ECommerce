using ECommerce.Data;
using ECommerce.Repositories;
using ECommerce.Utiltes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE},{CD.ADMIN_ROLE}, {CD.EMPLOYEE_ROLE}")]
    public class CategoryController : Controller
    {
        //ApplicationDbContext _context = new ApplicationDbContext();
        IRepository<Category> _CategoryRepository;//= new Repository<Category>();

        public CategoryController(IRepository<Category> categoryRepository)
        {
            _CategoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            //var categories = _context.Categories.AsQueryable(); 
            var categories = await _CategoryRepository.GetAsync();
            // filter 
            return View(categories.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View( new Category());
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error-Notification"] = "invalid Data";
                return View(category);
            }
            //_context.Categories.Add(category);
            //_context.SaveChanges();
            await _CategoryRepository.AddAsync(category);
            await _CategoryRepository.CommitAsync();
            //Response.Cookies.Append("Success-Notification", "category Created Successfully "); 
            TempData["Success-Notification"] = "category Created Successfully "; 
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE},{CD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(int id )
        {
            //var category = _context.Categories.FirstOrDefault(c=>c.Id == id); 
            var category =  await _CategoryRepository.GetOneAsync(c => c.Id == id);
            if (category == null)
            {
                return RedirectToAction("NotFoundPage" , "Home"); 
            }
            return View(category);
        }
        [HttpPost]
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE},{CD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(Category category)
        {
            //_context.Categories.Update(category);
            //_context.SaveChanges();
            _CategoryRepository.UpdateAsync(category);
            await _CategoryRepository.CommitAsync();

            TempData["Success-Notification"] = "category Updated Successfully ";
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE},{CD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            var category = await _CategoryRepository.GetOneAsync(c => c.Id == id);
            if (category == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            //_context.Categories.Remove(category);
            //_context.SaveChanges();
            _CategoryRepository.DeleteAsync(category);
            await _CategoryRepository.CommitAsync();

            TempData["Success-Notification"] = "category Deleted Successfully ";

            return RedirectToAction(nameof(Index)); 
        }
    }
}
