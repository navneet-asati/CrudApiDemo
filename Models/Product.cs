using System.ComponentModel.DataAnnotations;

namespace CrudApiDemo.Models
{
   public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string? Name { get; set; }

    [Range(1, 10000)]
    public decimal Price { get; set; }
}
}