using System.Collections.Generic;

namespace ABCRetailApp.Models
{
    public class DashboardViewModel
    {
        public List<Customer> Customers { get; set; }
        public List<Product> Products { get; set; }
        public List<string> ProductImages { get; set; }
        public List<Order> Orders { get; set; }
    }
}
