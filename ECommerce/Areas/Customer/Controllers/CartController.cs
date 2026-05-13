using ECommerce.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IRepository<Cart> _cartRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Product> _ProductRepository;


        public CartController(IRepository<Cart> cartRepository, UserManager<ApplicationUser> userManager, IRepository<Product> productRepository)
        {
            _cartRepository = cartRepository;
            _userManager = userManager;
            _ProductRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var carts = await _cartRepository.GetAsync(c => c.ApplicationUserId == user.Id, includes: [c => c.Product]);
            return View(carts);
        }
        public async Task<IActionResult> AddToCart(int count, int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var product = await _ProductRepository.GetOneAsync(p => p.Id == productId);
            if (product is null)
            {
                return NotFound();
            }
            var cartInDb = await _cartRepository.GetOneAsync(c => c.ProductId == productId && c.ApplicationUserId == user.Id);
            if (cartInDb != null)
            {
                cartInDb.Count += count;
                await _cartRepository.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            var cart = new Cart();
            cart.ApplicationUserId = user.Id;
            cart.ProductId = productId;
            cart.Count = count;
            cart.Price = product.Price - (product.Price * (product.Discount / 100));

            await _cartRepository.AddAsync(cart);
            await _cartRepository.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> IncrementCount(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var cartInDb = await _cartRepository.GetOneAsync(c => c.ProductId == productId && c.ApplicationUserId == user.Id);
            if (cartInDb is null)
            {
                return NotFound();
            }
            var product = await _ProductRepository.GetOneAsync(p => p.Id == productId);
            if ( product.Quantity > cartInDb.Count)
            {
                cartInDb.Count++;
            await _cartRepository.CommitAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DecrementCount(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var cartInDb = await _cartRepository.GetOneAsync(c => c.ProductId == productId && c.ApplicationUserId == user.Id);
            if (cartInDb is null)
            {
                return NotFound();
            }
            var product = await _ProductRepository.GetOneAsync(p => p.Id == productId);
            if ( cartInDb.Count > 1)
            {
                cartInDb.Count--;
                await _cartRepository.CommitAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DeleteProduct(int productId)
        {

            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var cartInDb = await _cartRepository.GetOneAsync(c => c.ProductId == productId && c.ApplicationUserId == user.Id);
            if (cartInDb is null)
            {
                return NotFound();
            }
            _cartRepository.DeleteAsync(cartInDb);
            await _cartRepository.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
