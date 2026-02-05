using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Api.Models.Entities;
using WebApplication1.Api.Models.DTOs.Maintenance;
using WebApplication1.Api.Services;

namespace WebApplication1.Api.Controllers;

/// <summary>
/// Controller for admin operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRole.Admin)]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;
    private readonly MaintenanceService _maintenanceService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        AdminService adminService,
        MaintenanceService maintenanceService,
        ILogger<AdminController> logger)
    {
        _adminService = adminService;
        _maintenanceService = maintenanceService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(List<User>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(new { success = true, data = users });
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("users/{id}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _adminService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { success = false, message = "User not found" });
        }
        return Ok(new { success = true, data = user });
    }

    /// <summary>
    /// Update user status (activate/deactivate)
    /// </summary>
    [HttpPut("users/{id}/status")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserStatusRequest request)
    {
        var result = await _adminService.UpdateUserStatusAsync(id, request.IsActive);
        return Ok(new { success = result.Success, message = result.Message });
    }

    /// <summary>
    /// Get all maintenance requests (admin view)
    /// </summary>
    [HttpGet("requests")]
    [ProducesResponseType(typeof(MaintenanceRequestListResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllRequests([FromQuery] MaintenanceRequestFilter filter)
    {
        var result = await _maintenanceService.GetAllRequestsAsync(filter);
        return Ok(new { success = true, data = result });
    }

    /// <summary>
    /// Get pending requests
    /// </summary>
    [HttpGet("requests/pending")]
    [ProducesResponseType(typeof(MaintenanceRequestListResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingRequests([FromQuery] MaintenanceRequestFilter filter)
    {
        var result = await _adminService.GetPendingRequestsAsync(filter);
        return Ok(new { success = true, data = result });
    }

    /// <summary>
    /// Update request status
    /// </summary>
    [HttpPut("requests/{id}/status")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRequestStatus(int id, [FromBody] AdminStatusUpdateRequest request)
    {
        var result = await _maintenanceService.UpdateStatusAsync(id, request);
        
        if (result.Success)
        {
            return Ok(new { success = true, message = result.Message });
        }

        return BadRequest(new { success = false, message = result.Message });
    }

    /// <summary>
    /// Assign request to a staff member
    /// </summary>
    [HttpPost("requests/{id}/assign")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> AssignRequest(int id, [FromBody] AssignRequestRequest request)
    {
        var result = await _adminService.AssignRequestAsync(id, request.AssignedToUserId);
        return Ok(new { success = result.Success, message = result.Message });
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(RequestStatistics), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatistics()
    {
        var stats = await _adminService.GetDashboardStatisticsAsync();
        return Ok(new { success = true, data = stats });
    }

    /// <summary>
    /// Get top users by requests
    /// </summary>
    [HttpGet("users/top")]
    [ProducesResponseType(typeof(List<UserRequestCount>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopUsers([FromQuery] int count = 10)
    {
        var users = await _adminService.GetTopUsersByRequestsAsync(count);
        return Ok(new { success = true, data = users });
    }

    /// <summary>
    /// Get recent activities
    /// </summary>
    [HttpGet("activities")]
    [ProducesResponseType(typeof(List<ActivityLog>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecentActivities([FromQuery] int count = 50)
    {
        var activities = await _adminService.GetRecentActivitiesAsync(count);
        return Ok(new { success = true, data = activities });
    }
}

/// <summary>
/// DTO for updating user status
/// </summary>
public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for assigning request
/// </summary>
public class AssignRequestRequest
{
    public int? AssignedToUserId { get; set; }
}

