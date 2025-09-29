using Microsoft.AspNetCore.Mvc;
using ABCRetailApp.Models;
using ABCRetailApp.Services;
using System.Threading.Tasks;

namespace ABCRetailApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AzureStorageService _storage;

        public HomeController(AzureStorageService storage)
        {
            _storage = storage;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _storage.GetAllCustomersAsync();
            var products = await _storage.GetAllProductsAsync();
            var orders = await _storage.GetOrdersAsync();

            var model = new HomeViewModel
            {
                Customers = customers,
                Products = products,
                Orders = orders
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(string name, string email)
        {
            var customer = new Customer
            {
                RowKey = Guid.NewGuid().ToString(),
                Name = name,
                Email = email
            };
            await _storage.AddCustomerAsync(customer);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(string name, decimal price, IFormFile image)
        {
            var product = new Product
            {
                RowKey = Guid.NewGuid().ToString(),
                Name = name,
                Price = price
            };

            await _storage.AddProductAsync(product);

            if (image != null)
                await _storage.UploadProductImageAsync(image, product.RowKey);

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
            await _storage.CreateOrderAsync(order);
            return RedirectToAction("Index");
        }
    }
}
