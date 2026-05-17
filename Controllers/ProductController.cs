
using CrudApiDemo.DTOs;
using CrudApiDemo.Interfaces;
using CrudApiDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize] // 🔐 Protected API
public class ProductController : ControllerBase
{
    private readonly IProductRepository _repo;
       public ProductController(IProductRepository repo)
    {
        _repo = repo;
       
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _repo.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _repo.GetById(id));

    [HttpPost]
    public async Task<IActionResult> Post(ProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price
        };

        await _repo.Add(product);
        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ProductDto dto)
    {
        var product = await _repo.GetById(id);
        if (product == null) return NotFound();

        product.Name = dto.Name;
        product.Price = dto.Price;

        await _repo.Update(product);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repo.Delete(id);
        return Ok();
    }
}