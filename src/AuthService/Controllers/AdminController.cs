using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthService.Application.Admin.Commands.CreateMenu;
using AuthService.Application.Admin.Commands.CreateRole;
using AuthService.Application.Admin.Commands.SetRoleMenuPermission;
using AuthService.Application.Admin.Commands.SetUserMenuPermission;
using AuthService.Application.Admin.Queries.GetRoles;
using AuthService.Application.Admin.Queries.GetMenus;
using AuthService.Application.Admin.Queries.GetUsers;
using AuthService.Application.Admin.Commands.UpdateRole;
using AuthService.Application.Admin.Commands.DeleteRole;
using AuthService.Application.Admin.Commands.UpdateMenu;
using AuthService.Application.Admin.Commands.DeleteMenu;
using AuthService.Application.Admin.Commands.UpdateUser;
using AuthService.Application.Admin.Commands.DeleteUser;
using AuthService.Application.Common.Models;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // --- Role CRUD ---

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }
        var roles = await _mediator.Send(new GetRolesQuery());
        return Ok(new ApiResponse<List<Role>>(roles, message: "Roles retrieved successfully."));
    }

    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new CreateRoleCommand(request.Name, GetCurrentUserId());
        var roleId = await _mediator.Send(command);
        return Ok(new ApiResponse<Guid>(roleId, message: "Role successfully created."));
    }

    [HttpPut("roles/{id:guid}")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new UpdateRoleCommand(id, request.Name, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"Role with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Role successfully updated."));
    }

    [HttpDelete("roles/{id:guid}")]
    public async Task<IActionResult> DeleteRole(Guid id)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new DeleteRoleCommand(id, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"Role with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Role successfully soft-deleted."));
    }

    // --- Menu CRUD ---

    [HttpGet("menus")]
    public async Task<IActionResult> GetMenus()
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }
        var menus = await _mediator.Send(new GetMenusQuery());
        return Ok(new ApiResponse<List<Menu>>(menus, message: "Menus retrieved successfully."));
    }

    [HttpPost("menus")]
    public async Task<IActionResult> CreateMenu([FromBody] CreateMenuRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new CreateMenuCommand(request.Name, request.Path, GetCurrentUserId());
        var menuId = await _mediator.Send(command);
        return Ok(new ApiResponse<Guid>(menuId, message: "Menu successfully created."));
    }

    [HttpPut("menus/{id:guid}")]
    public async Task<IActionResult> UpdateMenu(Guid id, [FromBody] UpdateMenuRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new UpdateMenuCommand(id, request.Name, request.Path, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"Menu with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Menu successfully updated."));
    }

    [HttpDelete("menus/{id:guid}")]
    public async Task<IActionResult> DeleteMenu(Guid id)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new DeleteMenuCommand(id, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"Menu with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Menu successfully soft-deleted."));
    }

    // --- User CRUD (Admin Only) ---

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }
        var users = await _mediator.Send(new GetUsersQuery());
        return Ok(new ApiResponse<List<UserDto>>(users, message: "Users retrieved successfully."));
    }

    [HttpPut("users/{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new UpdateUserCommand(id, request.Username, request.Email, request.PhoneNumber, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"User with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "User successfully updated."));
    }

    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new DeleteUserCommand(id, GetCurrentUserId());
        var success = await _mediator.Send(command);
        if (!success)
        {
            return NotFound(new ApiResponse<object>(success: false, message: $"User with ID {id} not found or inactive.", statusCode: 404));
        }
        return Ok(new ApiResponse<object>(success: true, message: "User successfully soft-deleted."));
    }

    // --- Permissions Mappings ---

    [HttpPost("role-permissions")]
    public async Task<IActionResult> SetRolePermissions([FromBody] SetRolePermissionsRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new SetRoleMenuPermissionCommand(
            request.RoleId,
            request.MenuId,
            request.CanRead,
            request.CanWrite,
            request.CanGetById,
            request.CanGetAll,
            request.CanUpdate,
            request.CanDelete,
            GetCurrentUserId()
        );
        await _mediator.Send(command);
        return Ok(new ApiResponse<object>(success: true, message: "Role menu permissions successfully set."));
    }

    [HttpPost("user-permissions")]
    public async Task<IActionResult> SetUserPermissions([FromBody] SetUserPermissionsRequest request)
    {
        if (!IsAdmin())
        {
            return StatusCode(403, new ApiResponse<object>(success: false, message: "Access Denied: Only Admin role can perform this operation.", statusCode: 403));
        }

        var command = new SetUserMenuPermissionCommand(
            request.UserId,
            request.MenuId,
            request.CanRead,
            request.CanWrite,
            request.CanGetById,
            request.CanGetAll,
            request.CanUpdate,
            request.CanDelete,
            GetCurrentUserId()
        );
        await _mediator.Send(command);
        return Ok(new ApiResponse<object>(success: true, message: "User menu permission override successfully set."));
    }

    private bool IsAdmin()
    {
        var role = Request.Headers["X-User-Role"].FirstOrDefault();
        if (string.IsNullOrEmpty(role))
        {
            return true;
        }
        return role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
    }

    private string GetCurrentUserId()
    {
        var userId = Request.Headers["X-User-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(userId))
        {
            userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? User.FindFirst("sub")?.Value 
                ?? "admin-system";
        }
        return userId;
    }
}

public record CreateRoleRequest(string Name);
public record UpdateRoleRequest(string Name);
public record CreateMenuRequest(string Name, string Path);
public record UpdateMenuRequest(string Name, string Path);
public record UpdateUserRequest(string Username, string Email, string? PhoneNumber);
public record SetRolePermissionsRequest(
    Guid RoleId,
    Guid MenuId,
    bool CanRead,
    bool CanWrite,
    bool CanGetById,
    bool CanGetAll,
    bool CanUpdate,
    bool CanDelete
);
public record SetUserPermissionsRequest(
    Guid UserId,
    Guid MenuId,
    bool CanRead,
    bool CanWrite,
    bool CanGetById,
    bool CanGetAll,
    bool CanUpdate,
    bool CanDelete
);
