using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ABCRetailers.Services.Interfaces;
using System.Security.Claims;

namespace ABCRetailers.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _cartService.GetCartAsync(userId);
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(string productId, int quantity = 1)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _cartService.AddToCartAsync(userId, productId, quantity);

                TempData["Success"] = "Product added to cart successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error adding product to cart: {ex.Message}";
            }

            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(string productId, int quantity)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _cartService.UpdateCartItemAsync(userId, productId, quantity);

                TempData["Success"] = "Cart updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating cart: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(string productId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _cartService.RemoveFromCartAsync(userId, productId);

                TempData["Success"] = "Item removed from cart successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error removing item from cart: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string shippingAddress)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var order = await _cartService.CheckoutAsync(userId, shippingAddress);

                TempData["Success"] = $"Order #{order.OrderId} placed successfully!";
                return RedirectToAction("Index", "Order");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error during checkout: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetCartSummary()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var itemCount = await _cartService.GetCartItemCountAsync(userId);
            var total = await _cartService.GetCartTotalAsync(userId);

            return Json(new { itemCount, total });
        }
    }
}