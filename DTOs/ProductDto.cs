using System.ComponentModel.DataAnnotations;

namespace CrudApiDemo.DTOs
{
    public class ProductDto
{
    [Required]
    public string? Name { get; set; }

    [Range(1, 10000)]
    public decimal Price { get; set; }
}
}