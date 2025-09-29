using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ABCRetailApp.Services;
using ABCRetailApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ABCRetailApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AzureStorageService _storageService;

        public DashboardController(AzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _storageService.GetAllCustomersAsync();
            var products = await _storageService.GetAllProductsAsync();
            var images = await _storageService.ListProductImagesAsync();
            var orders = await _storageService.GetOrdersAsync();

            ViewBag.TotalCustomers = customers.Count;
            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalOrders = orders.Count;
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending");
            ViewBag.TotalProductImages = images.Count;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(string name, string email, string phone)
        {
            var customer = new Customer
            {
                PartitionKey = "Customer",
                RowKey = Guid.NewGuid().ToString(),
                Name = name,
                Email = email,
                Phone = phone
            };

            await _storageService.AddCustomerAsync(customer);
            await _storageService.LogToFileAsync($"Added Customer: {name}");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(string name, string description, decimal price, IFormFile image)
        {
            var product = new Product
            {
                PartitionKey = "Product",
                RowKey = Guid.NewGuid().ToString(),
                Name = name,
                Description = description,
                Price = price
            };

            await _storageService.AddProductAsync(product);

            if (image != null)
                await _storageService.UploadProductImageAsync(image, product.RowKey);

            await _storageService.LogToFileAsync($"Added Product: {name}");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(string customerId, string productId, int quantity)
        {
            var order = new Order
            {
                OrderId = Guid.NewGuid().ToString(),       // ✅ matches model
    CustomerId = customerId,                   // ✅ matches model
    ProductId = productId,                     // ✅ matches model
    Quantity = quantity,
                Status = "Pending" // Ensure Status exists in Order model
            };

            await _storageService.CreateOrderAsync(order);
            await _storageService.LogToFileAsync($"Created Order: {order.OrderId}");
            return RedirectToAction("Index");
        }
    }
}
