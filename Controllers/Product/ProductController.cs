using Managament.DTO.Request;
using Managament.Services.CRUD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Managament.Controllers.Product
{
    [Route("api/product")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

    public ProductController(ProductService productService)
    {
        _productService = productService;
    }

    // 1. Create
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ProductRequest request)
    {
        var result = await _productService.CreateProduct(request);
        return StatusCode(201, result);
    }

    // 2. Update
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductRequest request)
    {
        var result = await _productService.UpdateProduct(id, request);
        return Ok(result);
    }

    // 3. Delete
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteProduct(id);
        return Ok(result);
    }

    // 4. Get By Id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetProductById(id);
        return Ok(result);
    }

    // 5. Get List Prodcut By Store
    [HttpGet("list/{storeId}")]
    public async Task<IActionResult> GetListByStore(int storeId)
    {
        var result = await _productService.GetProductsByStore(storeId);
        return Ok(result);
    }
    }
}
