using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Helpers;

namespace ClientTicketingSystem.Application.Services.Interfaces;
public interface IProductService
{
    Task<ApiResponse<ProductDto>> GetProductById(Guid ProductId);
    Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProducts();
    Task<ApiResponse<CreateProductDto>> CreateProduct(CreateProductDto CatDto, Guid UserId);
    Task<ApiResponse<UpdateProductDto>> UpdateProduct(UpdateProductDto CatDto);
    Task<ApiResponse<bool>> DeleteProduct(Guid Id);
}
