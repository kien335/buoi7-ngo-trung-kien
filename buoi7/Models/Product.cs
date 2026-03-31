using System.ComponentModel.DataAnnotations;

namespace buoi7.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "product name is required")]
        public string? Name { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        //foreign key for category
        public int CategoryId { get; set; }
        //Navigation property for ralated category
        public Category? Category { get; set; }
    }
}
