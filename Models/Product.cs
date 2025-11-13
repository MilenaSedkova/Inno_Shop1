using System.ComponentModel.DataAnnotations;
using UserService.Models;

namespace ProductService.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Укажите имя продукта")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage ="Укажите цену товара")]
        public decimal Price { get; set; }
        [Required(ErrorMessage ="Укажите цену товара")]
        public string? availibility { get; set; }
        [Required(ErrorMessage ="Укажите доступность товара")]
        public int IdOfAuthor { get; set; } 
        public DateTime Date {  get; set; } 
    }
}
