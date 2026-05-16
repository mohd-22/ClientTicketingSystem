using ClientTicketingSystem.Application.Dtos;
using ClientTicketingSystem.Application.Services;
using ClientTicketingSystem.Application.Services.Interfaces;
using ClientTicketingSystem.CORE.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClientTicketingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductModulesController : ControllerBase
    {
        IProductModuleService _moduleService;
        public ProductModulesController(IProductModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [Authorize(Roles = $"{nameof(UserRole.Manager)}")]
        [HttpPost("CreateModule")]
        public async Task<ActionResult> CreateModule(CreateModuleDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userId, out Guid userGuid))
                return Unauthorized();
            var result = await _moduleService.CreateModuleAsync(dto, userGuid);
            return StatusCode(result.StatusCode, result);

        }

        [HttpGet("GetModule/{Id}")]
        public async Task<ActionResult> GetModule(Guid Id)
        {
            var result = await _moduleService.GetModuleByIdAsync(Id);
            return StatusCode(result.StatusCode, result);

        }

        [HttpGet("GetAllModules")]
        public async Task<ActionResult> GetAllModules()
        {
            var result = await _moduleService.GetAllModulesAsync();
            return StatusCode(result.StatusCode, result);

        }
        [Authorize(Roles = $"{nameof(UserRole.Manager)}")]
        [HttpPost("UpdateModules")]
        public async Task<ActionResult> UpdateModule(UpdateProductDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userId, out Guid userGuid))
                return Unauthorized();
            var result = await _moduleService.UpdateModule(dto, userGuid);
            return StatusCode(result.StatusCode, result);

        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult> DeleteModule(Guid Id)
        {
            var result = await _moduleService.DeleteModule(Id);
            return StatusCode(result.StatusCode, result);

        }
    }
}
