using Microsoft.AspNetCore.Mvc;
using ProductsWebAPI.Models;
using ProductsWebAPI.Services.Interfaces;

namespace ProductsWebAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;
    public ProductController(IProductService service)
    {
        _service=service;
    }

    //Get:api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products =await _service.GetAllAsync();
        return Ok(products);
    }

    //Get:api/products/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product =await _service.GetByIdAsync(id);
        if(product==null)
           return NotFound();
        return Ok(product);
    }

    //Post:api/products
    [HttpPost]
    public async Task<IActionResult>Create(Product product)
    {
        try
        {
            var result =await _service.AddAsync(product);
            return CreatedAtAction(nameof(GetById),new {id =result.Id},result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }

    //Put:api/products/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult>Update(int id ,Product product)
    {
        try
        {
            bool updated =await _service.UpdatedAsync(id,product);
            if(!updated)
                return NotFound();
            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    //Delete:api/products/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult>Delete(int id)
    {
        bool deleted =await _service.DeleteAsync(id);

        if(!deleted)
           return NotFound();
        return Ok("Product deleted successfully.");
    }
}