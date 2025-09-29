using System.Collections.Generic;

namespace ABCRetailApp.Models
{
    public class HomeViewModel
    {
        public List<Customer> Customers { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
}
