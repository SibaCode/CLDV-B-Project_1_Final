using Microsoft.AspNetCore.Mvc;
using ABCRetailApp.Services;
using ABCRetailApp.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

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
    var images = await _storageService.ListProductImagesAsync(); // list of blob names
    var orders = await _storageService.GetOrdersAsync();

    // Assign ImageUrl to each product (assumes all images in same folder)
    foreach (var product in products)
    {
var blobName = images.FirstOrDefault(i => i.StartsWith(product.RowKey));
        if (!string.IsNullOrEmpty(blobName))
        {
            // Replace with your blob URL pattern
product.ImageUrl = $"https://sibacldvb.blob.core.windows.net/product-images/{blobName}";
        } 
    }

    var vm = new HomeViewModel
    {
        Customers = customers,
        Products = products,
        Orders = orders
    };

    return View(vm);
}

        [HttpPost]
        public async Task<IActionResult> AddCustomer(string name, string email, string phone)
        {
            var customer = new Customer
            {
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
                OrderId = Guid.NewGuid().ToString(),
                CustomerId = customerId,
                ProductId = productId,
                Quantity = quantity
            };

            await _storageService.CreateOrderAsync(order);
            await _storageService.LogToFileAsync($"Created Order: {order.OrderId}");

            return RedirectToAction("Index");
        }
    }
}
