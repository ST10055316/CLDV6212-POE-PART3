using ABCRetailers.Models;
using ABCRetailers.Services.Interfaces;
using ABCRetailers.ViewModels; // Add this using statement
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    [Authorize(Roles = UserRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(IProductService productService,
                             IOrderService orderService,
                             UserManager<ApplicationUser> userManager)
        {
            _productService = productService;
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            var orders = await _orderService.GetAllOrdersAsync();

            var viewModel = new AdminDashboardViewModel
            {
                Products = products,
                Orders = (List<Order>)orders,
                TotalProducts = products.Count(),
                TotalOrders = orders.Count(),
                PendingOrders = orders.Count(o => o.Status == "Submitted"),
                TotalRevenue = orders.Where(o => o.Status == "Completed").Sum(o => o.TotalPrice)
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(string orderId, string status)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _orderService.UpdateOrderAsync(order);
                TempData["SuccessMessage"] = $"Order status updated to {status}";
            }
            else
            {
                TempData["ErrorMessage"] = "Order not found";
            }

            return RedirectToAction("Orders");
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = _userManager.Users.ToList();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles.ToList()
                });
            }

            return View(userViewModels);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && user.UserName != User.Identity.Name)
            {
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deleting user";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot delete your own account or user not found";
            }

            return RedirectToAction("Users");
        }
    }

    // REMOVE THESE CLASSES - They are duplicates and causing the conflict
    // public class AdminDashboardViewModel
    // {
    //     public IEnumerable<Product> Products { get; set; } = new List<Product>();
    //     public IEnumerable<Order> Orders { get; set; } = new List<Order>();
    //     public int TotalProducts { get; set; }
    //     public int TotalOrders { get; set; }
    //     public int PendingOrders { get; set; }
    // }

    public class UserViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
    }
}