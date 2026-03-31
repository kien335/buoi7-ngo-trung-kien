using buoi7.Models;
using System.ComponentModel.DataAnnotations;

namespace buoi7.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string? CategoryName { get; set; }
        public List<Product>? Products { get; set; }
    }
}
