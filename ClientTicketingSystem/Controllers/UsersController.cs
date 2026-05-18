using ClientTicketingSystem.Application.Services.Interfaces;
using ClientTicketingSystem.Core.Dtos;
using ClientTicketingSystem.CORE.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientTicketingSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = nameof(UserRole.Manager))]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }


    [Authorize(Roles = $"{nameof(UserRole.Manager)},{nameof(UserRole.Employee)}")]
    [HttpGet("GetAllUsers")]
    public async Task<ActionResult> GetAllUsers(
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] UserRole? role,
        [FromQuery] bool? isActive,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 4)
    {
        _logger.LogInformation(
            "GetAllUsers requested with search={Search}, sort={Sort}, role={Role}, isActive={IsActive}, pageIndex={PageIndex}, pageSize={PageSize}",
            search, sort, role, isActive, pageIndex, pageSize);

        var result = await _userService.GetAllUsersAsync(search, sort, role, isActive, pageIndex, pageSize);

        _logger.LogDebug("GetAllUsers returned status {StatusCode}", result.StatusCode);
        return StatusCode(result.StatusCode, result);
    }

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpGet("GetUserById/{id}")]
    public async Task<ActionResult> GetUserById(Guid id)
    {
        _logger.LogInformation("GetUserById requested for {UserId}", id);
        var result = await _userService.GetUserByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpPost("Activate/{id}")]
    public async Task<ActionResult> ActivateUser(Guid id)
    {
        _logger.LogInformation("ActivateUser requested for {UserId}", id);
        var result = await _userService.ActivateUserAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpPost("Deactivate/{id}")]
    public async Task<ActionResult> DeactivateUser(Guid id)
    {
        _logger.LogInformation("DeactivateUser requested for {UserId}", id);
        var result = await _userService.DeactivateUserAsync(id);
        return StatusCode(result.StatusCode, result);
    }
    [Authorize(Roles = nameof(UserRole.Manager))]
    [HttpPost("AddEmployee")]   
    public async Task<ActionResult> AddEmployee(UserRegistraionDto userRegistraionDto)
    {
        //_logger.LogInformation("Add Employee requested for {UserId}", id);
        var result = await _userService.CreateUserAsync(userRegistraionDto);
        return StatusCode(result.StatusCode, result);
    }


}
