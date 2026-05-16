using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Helpers;
using ClientTicketingSystem.Application.Services.Interfaces;
using ClientTicketingSystem.CORE.Models;
using ClientTicketingSystem.CORE.Models.Enums;
using SupportHub.DATA.Repositories.Interfaces;

namespace ClientTicketingSystem.Application.Services;
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<ApiResponse<ProductDto>> GetProductById(Guid ProductId)
    {

        var Product = await _unitOfWork.Products.GetProductWithItemsAsync(ProductId);

        if (Product == null) { return new ApiResponse<ProductDto> { Success = false, Message = "Product not found", StatusCode = 404 }; }
        var ProductDto = new ProductDto
        {
            Id = Product.Id,
            Name = Product.Name,
            Description = Product.Description,
            Modules = Product.ProductModules!.Select(i => new ModuleDto
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description
            }).ToList()



        };
        return new ApiResponse<ProductDto> { Success = true, Message = "Product Retrieved Succesfully", Data = ProductDto, StatusCode = 200 };
    }
    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProducts()
    {
        var products = await _unitOfWork.Products.GetAllAsync();
        var productsDtos = products.Select(Product => new ProductDto
        {
            Id = Product.Id,
            Name = Product.Name,
            Description = Product.Description
        });
        return new ApiResponse<IEnumerable<ProductDto>> { Success = true, Message = "Products Retrieved Succesfully", Data = productsDtos, StatusCode = 200 };
    }
    public async Task<ApiResponse<CreateProductDto>> CreateProduct(CreateProductDto CatDto, Guid UserId)
    {
        var Product = await _unitOfWork.Products.AnyAsync(x => x.Name == CatDto.Name);
        if (Product == true)
        {
           return new ApiResponse<CreateProductDto> { Success = false, Message = "Product with the same name already exists", StatusCode = 400 };   
        }
        var NewProduct = new Product
        {
            Name = CatDto.Name,
            Description = CatDto.Description,
            CreatedBy = UserId,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Products.AddAsync(NewProduct);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<CreateProductDto> { Success = true, Message = "Products Created Succesfully", Data = CatDto, StatusCode = 201 };

    }
    public async Task<ApiResponse<UpdateProductDto>> UpdateProduct(UpdateProductDto CatDto)
    {
        var Product = await _unitOfWork.Products.GetByIdAsync(CatDto.Id);
        if (Product == null)
        {
             return new ApiResponse<UpdateProductDto> { Success = false, Message = "Product not found", StatusCode = 404 };
        }

        Product.Name = CatDto.Name;
        Product.Description = CatDto.Description;

        _unitOfWork.Products.Update(Product);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<UpdateProductDto> { Success = true, Message = "Products Retrieved Succesfully", Data = CatDto, StatusCode = 200 };

    }
    public async Task<ApiResponse<bool>> DeleteProduct(Guid Id)
    {
        var Product = await _unitOfWork.Products.GetByIdAsync(Id);
        if (Product == null) { return new ApiResponse<bool> { Success = false, Message = "Product not found", StatusCode = 404 }; }

        var hasLinkedRequests = await _unitOfWork.Tickets.AnyAsync(r =>
            r.ProductModule!.ProductId == Id &&
            r.Status != TicketStatus.Closed);
        if (hasLinkedRequests)
        {
            return new ApiResponse<bool> { Success = false, Message = "There Are Tickets associated with this Product!", StatusCode = 400 };
        }
        _unitOfWork.Products.Delete(Product);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<bool> { Success = true, Message = "Product Deleted Successfully", Data = true, StatusCode = 200 };
    }
}
