using ECommerce.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace ECommerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IRepository<Cart> _cartRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Models.Product> _ProductRepository;
        private readonly IRepository<Promotion> _promotionRepository;

        public CartController(IRepository<Cart> cartRepository, UserManager<ApplicationUser> userManager, IRepository<Models.Product> productRepository, IRepository<Promotion> promotionRepository)
        {
            _cartRepository = cartRepository;
            _userManager = userManager;
            _ProductRepository = productRepository;
            _promotionRepository = promotionRepository;
        }

        public async Task<IActionResult> Index(string code)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            if (code != null)
            {
                var promotion = await _promotionRepository.GetOneAsync(p => p.Code == code &&
                    p.IsValid == true &&
                    DateTime.Now < p.ValidTo &&
                    p.MaxUsage > 0
                    );
                if (promotion != null)
                {
                    var cart = await _cartRepository.GetOneAsync(c => c.ApplicationUserId == user.Id
                    && c.ProductId == promotion.ProductId
                    );
                    if (cart != null)
                    {
                        cart.Price = cart.Price - (cart.Price * promotion.Discount / 100m);
                        await _cartRepository.CommitAsync();
                        promotion.MaxUsage--;
                        await _promotionRepository.CommitAsync();
                        TempData["Success-Notification"] = "Promotion applied successfully";
                    }
                    else
                    {
                        TempData["Error-Notification"] = "There is no Product item for this promotion";
                    }

                }
                else
                {
                    TempData["Error-Notification"] = "Invalied/Expired promotion";
                }
            }

            var carts = await _cartRepository.GetAsync(c => c.ApplicationUserId == user.Id, includes: [c => c.Product]);
            var TotalPrice = carts.Sum(c => c.Price * c.Count);
            ViewBag.TotalPrice = TotalPrice;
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
            if (product.Quantity > cartInDb.Count)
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
            if (cartInDb.Count > 1)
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
        public async Task<IActionResult> Pay()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return NotFound();

            var carts = await _cartRepository.GetAsync(
                c => c.ApplicationUserId == user.Id,
                includes: [c => c.Product]
            );

            if (carts == null || !carts.Any())
                return NotFound();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",

                SuccessUrl = $"{Request.Scheme}://{Request.Host}/Customer/Cart/Success?session_id={{CHECKOUT_SESSION_ID}}",

                CancelUrl = $"{Request.Scheme}://{Request.Host}/Customer/Cart/Index"
            };

            foreach (var cart in carts)
            {
                var item = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",

                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = cart.Product.Name,
                            Description = cart.Product.Description
                        },

                        UnitAmount = (long)(cart.Price * 100)
                    },

                    Quantity = cart.Count
                };

                options.LineItems.Add(item);
            }

            var service = new SessionService();

            var session = await service.CreateAsync(options);

            return Redirect(session.Url);
        }

        public async Task<IActionResult> Success(string session_id)
        {
            try
            {
                var service = new SessionService();
                var session = await service.GetAsync(session_id);

                if (session.PaymentStatus != "paid")
                    return Content("Payment not paid");

                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                    return Content("User is null");

                var carts = await _cartRepository.GetAsync(
                    c => c.ApplicationUserId == user.Id,
                    includes: [c => c.Product]);

                await _cartRepository.CommitAsync();

                TempData["Success-Notification"] = "Payment completed successfully";

                return RedirectToAction("Index", "Home", new { area = "Customer" });
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }
    }
}
