using ProductAPI.Models;

namespace ProductAPI.Services
{
    public class DataStore
    {
        public static List<User> Users = new List<User>
        {
            new User { Username = "admin", Password = "admin123", Role = "Admin" },
            new User { Username = "user", Password = "user123", Role = "User" }
        };

        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop Dell XPS 13", Price = 25000000, Description = "Laptop cao cấp", Stock = 10 },
            new Product { Id = 2, Name = "iPhone 15 Pro", Price = 30000000, Description = "Điện thoại flagship", Stock = 15 },
            new Product { Id = 3, Name = "Samsung Galaxy S24", Price = 22000000, Description = "Android cao cấp", Stock = 20 }
        };

        public static int NextProductId = 4;
    }
}