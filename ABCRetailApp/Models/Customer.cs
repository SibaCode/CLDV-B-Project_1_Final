using Azure;
using Azure.Data.Tables;

namespace ABCRetailApp.Models
{
    public class Customer : ITableEntity
    {
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }  // Added

        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
    }
}
