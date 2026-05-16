using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Helpers;
using ClientTicketingSystem.Application.Services.Interfaces;
using ClientTicketingSystem.CORE.Models;
using SupportHub.DATA.Repositories.Interfaces;

namespace ClientTicketingSystem.Application.Services;
public class ProductModuleService : IProductModuleService
{
    private readonly IUnitOfWork _unitOfWork;
    public ProductModuleService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<CreateModuleDto>> CreateModuleAsync(CreateModuleDto dto, Guid UserId)
    {

        var categoryExists = await _unitOfWork.Products.GetByIdAsync(dto.ProdutId);
        if (categoryExists == null)
        {
           return new ApiResponse<CreateModuleDto> { Success = false, Message = "Product not found", StatusCode = 404 };
        }
        var module = new ProductModule
        {
            Name = dto.Name,
            Description = dto.Description,
            ProductId = dto.ProdutId,
            CreatedBy = UserId,
            CreatedDate = DateTime.Now
            
            
        };
        await _unitOfWork.ProdectModules.AddAsync(module);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<CreateModuleDto> { Success = true, Data = dto,Message = "Product Created Successfully", StatusCode = 201 };
    }
    public async Task<ApiResponse<CreateModuleDto>> GetModuleByIdAsync(Guid Id)
    {
        var module = await _unitOfWork.ProdectModules.GetByIdAsync(Id);
        if (module == null)
        {
            return new ApiResponse<CreateModuleDto> { Success = false, Message = "Module not found", StatusCode = 404 };
        }

        var moduleDto = new CreateModuleDto
        {
            Name = module.Name,
            Description = module.Description,
            ProdutId = module.ProductId
        };
        return new ApiResponse<CreateModuleDto> { Success = true, Message = "Module Retrieved Successfully", Data = moduleDto, StatusCode = 200 };
    }
    public async Task<ApiResponse<IEnumerable<CreateModuleDto>>> GetAllModulesAsync()
    {
        var modules = await _unitOfWork.ProdectModules.GetAllAsync();

        var moduleDtos = modules.Select(module => new CreateModuleDto
        {
            Name = module.Name,
            Description = module.Description,
            ProdutId = module.ProductId
        });

        return new ApiResponse<IEnumerable<CreateModuleDto>> { Success = true, Message = "Modules Retrieved Successfully", Data = moduleDtos, StatusCode = 200 };
    }
    public async Task<ApiResponse<UpdateProductDto>> UpdateModule(UpdateProductDto moduleDto, Guid UserId)
    {

        var module = await _unitOfWork.ProdectModules.GetByIdAsync(moduleDto.Id);

        if (module == null)
        {
            return new ApiResponse<UpdateProductDto> { Success = false, Message = "Module not found", StatusCode = 404 };
        }

        module.Id = moduleDto.Id;
        module.Name = moduleDto.Name;
        module.Description = moduleDto.Description;
        module.LastUpdatedBy = UserId;
        module.LastUpdatedDate = DateTime.UtcNow;

        _unitOfWork.ProdectModules.Update(module);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<UpdateProductDto> { Success = true, Message = "Module Updated Successfully", Data = moduleDto, StatusCode = 200 };

    }
    public async Task<ApiResponse<bool>> DeleteModule(Guid Id)
    {
        var module = await _unitOfWork.ProdectModules.GetByIdAsync(Id);
        if (module == null) { return new ApiResponse<bool> { Success = false, Message = "Module not found", StatusCode = 404 }; }

        var tickets = await _unitOfWork.Tickets.AnyAsync(x => x.ProductMoudleId == Id);
        if (tickets == true)
        {
            return new ApiResponse<bool> { Success = false, Message = "Cannot delete module with linked tickets", StatusCode = 400 };
        }
        _unitOfWork.ProdectModules.Delete(module);
        await _unitOfWork.CompleteAsync();
        return new ApiResponse<bool> { Success = true, Message = "Module Deleted Successfully", Data = true, StatusCode = 200 };
    }
}
