using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using ABCRetailApp.Models;
using System.Text;
using Newtonsoft.Json;

namespace ABCRetailApp.Services
{
    public class AzureStorageService
    {
        private readonly TableServiceClient _tableService;
        private readonly BlobContainerClient _blobClient;
        private readonly QueueClient _queueClient;
        private readonly ShareClient _fileClient;

        public AzureStorageService(string tableConn, string blobConn, string queueConn, string fileConn)
        {
            if (string.IsNullOrWhiteSpace(tableConn)) throw new ArgumentNullException(nameof(tableConn));
    if (string.IsNullOrWhiteSpace(blobConn)) throw new ArgumentNullException(nameof(blobConn));
    if (string.IsNullOrWhiteSpace(queueConn)) throw new ArgumentNullException(nameof(queueConn));
    if (string.IsNullOrWhiteSpace(fileConn)) throw new ArgumentNullException(nameof(fileConn));

    _tableService = new TableServiceClient(tableConn);

    _blobClient = new BlobContainerClient(blobConn, "product-images");
    _blobClient.CreateIfNotExists();

    _queueClient = new QueueClient(queueConn, "orders");
    _queueClient.CreateIfNotExists();

    _fileClient = new ShareClient(fileConn, "logs");
    _fileClient.CreateIfNotExists();
        }

        // ---------------- Table Storage ----------------
        public async Task AddCustomerAsync(Customer customer)
        {
            var table = _tableService.GetTableClient("Customers");
            await table.CreateIfNotExistsAsync();
            await table.AddEntityAsync(customer);
        }

        public async Task AddProductAsync(Product product)
        {
            var table = _tableService.GetTableClient("Products");
            await table.CreateIfNotExistsAsync();
            await table.AddEntityAsync(product);
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            var table = _tableService.GetTableClient("Customers");
            var results = table.QueryAsync<Customer>();
            var list = new List<Customer>();
            await foreach (var customer in results)
                list.Add(customer);
            return list;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var table = _tableService.GetTableClient("Products");
            var results = table.QueryAsync<Product>();
            var list = new List<Product>();
            await foreach (var product in results)
                list.Add(product);
            return list;
        }

        // ---------------- Blob Storage ----------------
        public async Task UploadProductImageAsync(IFormFile file, string productId)
        {
            var blob = _blobClient.GetBlobClient($"{productId}/{file.FileName}");
            using var stream = file.OpenReadStream();

            // Overwrite by deleting first (optional)
            await blob.DeleteIfExistsAsync();
            
            await blob.UploadAsync(stream, new Azure.Storage.Blobs.Models.BlobUploadOptions
            {
                HttpHeaders = new Azure.Storage.Blobs.Models.BlobHttpHeaders
                {
                    ContentType = file.ContentType
                }
            });
        }

        public async Task<List<string>> ListProductImagesAsync()
        {
            var items = new List<string>();
            await foreach (var blobItem in _blobClient.GetBlobsAsync())
                items.Add(blobItem.Name);
            return items;
        }

        // ---------------- Queue Storage ----------------
        public async Task CreateOrderAsync(Order order)
        {
            string message = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(order)));
            await _queueClient.SendMessageAsync(message);
        }

        public async Task<List<Order>> GetOrdersAsync()
        {
            var messages = await _queueClient.ReceiveMessagesAsync(maxMessages: 32);
            var orders = new List<Order>();

            foreach (var msg in messages.Value)
            {
                string json = Encoding.UTF8.GetString(Convert.FromBase64String(msg.MessageText));
                orders.Add(JsonConvert.DeserializeObject<Order>(json));
            }

            return orders;
        }

        // ---------------- File Storage ----------------
        public async Task LogToFileAsync(string logMessage)
        {
            var rootDir = _fileClient.GetRootDirectoryClient();
            var fileClient = rootDir.GetFileClient($"log-{DateTime.Now:yyyy-MM-dd}.txt");

            byte[] bytes = Encoding.UTF8.GetBytes(logMessage + Environment.NewLine);
            using var stream = new MemoryStream(bytes);

            await fileClient.CreateAsync(bytes.Length);
            await fileClient.UploadAsync(stream);
        }
    }
}
