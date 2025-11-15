using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using ABCRetailers.Services.Interfaces;
using ABCRetailers.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IFunctionsApi _functionsApi;

        public OrderController(IFunctionsApi functionsApi)
        {
            _functionsApi = functionsApi;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _functionsApi.GetOrdersAsync();
            return View(orders);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = await PopulateDropdownsAsync(new OrderCreateViewModel());
            viewModel.OrderDate = DateTime.Now;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var request = new OrderCreateRequest
                    {
                        CustomerId = model.CustomerId,
                        ProductId = model.ProductId,
                        Quantity = model.Quantity,
                        OrderDate = model.OrderDate
                    };

                    var newOrder = await _functionsApi.CreateOrderAsync(request);
                    TempData["Success"] = $"Order {newOrder.OrderId} created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (HttpRequestException ex)
                {
                    ModelState.AddModelError("", $"API Error when creating order: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"A general error occurred: {ex.Message}");
                }
            }

            var viewModel = await PopulateDropdownsAsync(model);
            return View(viewModel);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var order = await _functionsApi.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var order = await _functionsApi.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _functionsApi.DeleteOrderAsync(id);
                TempData["Success"] = "Order deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting order: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<JsonResult> GetProductPrice(string productId)
        {
            try
            {
                var product = await _functionsApi.GetProductByIdAsync(productId);
                if (product != null)
                {
                    return Json(new
                    {
                        success = true,
                        price = product.Price,
                        stock = product.StockQuantity,
                        productName = product.Name,
                    });
                }
                return Json(new { success = false, message = "Product not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(string id, string newStatus)
        {
            try
            {
                await _functionsApi.UpdateOrderStatusAsync(id, newStatus);
                return Json(new { success = true, message = $"Order status updated to {newStatus}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task<OrderCreateViewModel> PopulateDropdownsAsync(OrderCreateViewModel model)
        {
            model.Customers = await _functionsApi.GetCustomersAsync();
            model.Products = await _functionsApi.GetProductsAsync();
            model.Customers ??= new List<Customer>();
            model.Products ??= new List<Product>();
            return model;
        }
    }
}