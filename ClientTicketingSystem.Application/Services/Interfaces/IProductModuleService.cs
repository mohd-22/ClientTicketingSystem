using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Helpers;

namespace ClientTicketingSystem.Application.Services.Interfaces;
public interface IProductModuleService
{
    Task<ApiResponse<CreateModuleDto>> CreateModuleAsync(CreateModuleDto dto, Guid UserId);
    Task<ApiResponse<CreateModuleDto>> GetModuleByIdAsync(Guid Id);
    Task<ApiResponse<IEnumerable<CreateModuleDto>>> GetAllModulesAsync();
    Task<ApiResponse<UpdateProductDto>> UpdateModule(UpdateProductDto Itemdto,Guid UserdId);
    Task<ApiResponse<bool>> DeleteModule(Guid Id);
}
