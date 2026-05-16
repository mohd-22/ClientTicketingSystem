using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Services.Interfaces;
using ClientTicketingSystem.CORE.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClientTicketingSystem.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    IProductService _ProductService;

    public ProductsController(IProductService ProductService)
    {
        _ProductService = ProductService;
    }

    [HttpGet("GetProductById/{id}")]
    public async Task<ActionResult> GetProductById(Guid id)
    {
        var result = await _ProductService.GetProductById(id);
        return StatusCode(result.StatusCode, result);

    }
    [HttpGet("GetAllProducts")]
    public async Task<ActionResult> GetAllCategories()
    {
        var result = await _ProductService.GetAllProducts();
        return StatusCode(result.StatusCode, result);

    }
    

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpPost("CreateProduct")]
    public async Task<ActionResult> CreateProduct(CreateProductDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userId, out Guid userGuid))
            return Unauthorized();

        var result = await _ProductService.CreateProduct(dto, userGuid);
        return StatusCode(result.StatusCode, result);

    }

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpPost("UpdateProduct")]
    public async Task<ActionResult> UpdateProduct(UpdateProductDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userId, out Guid userGuid))
            return Unauthorized();
        var result = await _ProductService.UpdateProduct(dto);
        return StatusCode(result.StatusCode, result);

    }

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpDelete("{Id}")]
    public async Task<ActionResult> DeleteItem(Guid Id)
    {
        var result = await _ProductService.DeleteProduct(Id);
        return StatusCode(result.StatusCode, result);

    }
}
