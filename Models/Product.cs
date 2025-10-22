// Asegúrate de que este namespace coincida con el de tu HomeController
namespace MiTiendaMVC.Models 
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
    }
}