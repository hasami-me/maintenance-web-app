using Microsoft.EntityFrameworkCore;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.DTOs.Maintenance;
using WebApplication1.Api.Models.Entities;
using WebApplication1.Api.Configuration;
using Microsoft.Extensions.Options;

namespace WebApplication1.Api.Services;

/// <summary>
/// Service for handling maintenance request operations
/// </summary>
public class MaintenanceService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MaintenanceService> _logger;
    private readonly NotificationService _notificationService;

    public MaintenanceService(
        ApplicationDbContext context,
        ILogger<MaintenanceService> logger,
        NotificationService notificationService)
    {
        _context = context;
        _logger = logger;
        _notificationService = notificationService;
    }

    /// <summary>
    /// Create a new maintenance request
    /// </summary>
    public async Task<(bool Success, string? Message, MaintenanceRequest? Request)> CreateRequestAsync(
        int userId, CreateMaintenanceRequest request)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return (false, "User not found", null);
            }

            var maintenanceRequest = new MaintenanceRequest
            {
                UserId = userId,
                Title = request.Title,
                Category = request.Category,
                Description = request.Description,
                Priority = request.Priority,
                Location = request.Location,
                Notes = request.Notes,
                ScheduledDate = request.ScheduledDate,
                Status = RequestStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _context.MaintenanceRequests.AddAsync(maintenanceRequest);
            await _context.SaveChangesAsync();

            _logger.LogInformation("New maintenance request created: {RequestId} by User {UserId}", 
                maintenanceRequest.Id, userId);

            // Trigger notifications
            await _notificationService.NotifyNewRequestAsync(maintenanceRequest);

            return (true, "Maintenance request created successfully", maintenanceRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating maintenance request");
            return (false, "An error occurred while creating the request", null);
        }
    }

    /// <summary>
    /// Get maintenance request by ID
    /// </summary>
    public async Task<MaintenanceRequestResponse?> GetRequestByIdAsync(int requestId)
    {
        var request = await _context.MaintenanceRequests
            .Include(r => r.User)
            .Include(r => r.AssignedToUser)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            return null;

        return MapToResponse(request);
    }

    /// <summary>
    /// Get all maintenance requests with filters (admin)
    /// </summary>
    public async Task<MaintenanceRequestListResponse> GetAllRequestsAsync(MaintenanceRequestFilter filter)
    {
        var query = _context.MaintenanceRequests
            .Include(r => r.User)
            .Include(r => r.AssignedToUser)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(r => r.Status == filter.Status);

        if (!string.IsNullOrEmpty(filter.Priority))
            query = query.Where(r => r.Priority == filter.Priority);

        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(r => r.Category == filter.Category);

        if (filter.UserId.HasValue)
            query = query.Where(r => r.UserId == filter.UserId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(r => r.CreatedAt >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(r => r.CreatedAt <= filter.ToDate.Value);

        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            query = query.Where(r => 
                r.Title.Contains(filter.SearchTerm) || 
                r.Description.Contains(filter.SearchTerm) ||
                r.Location.Contains(filter.SearchTerm));
        }

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply sorting
        query = ApplySorting(query, filter.SortBy, filter.SortOrder);

        // Apply pagination
        var requests = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

        return new MaintenanceRequestListResponse
        {
            Requests = requests.Select(MapToResponse).ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalPages = totalPages,
            HasPreviousPage = filter.Page > 1,
            HasNextPage = filter.Page < totalPages
        };
    }

    /// <summary>
    /// Get requests for a specific user
    /// </summary>
    public async Task<List<MaintenanceRequestResponse>> GetUserRequestsAsync(int userId)
    {
        var requests = await _context.MaintenanceRequests
            .Include(r => r.User)
            .Include(r => r.AssignedToUser)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return requests.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Update a maintenance request
    /// </summary>
    public async Task<(bool Success, string? Message)> UpdateRequestAsync(
        int requestId, UpdateMaintenanceRequest request)
    {
        try
        {
            var existingRequest = await _context.MaintenanceRequests.FindAsync(requestId);
            if (existingRequest == null)
            {
                return (false, "Maintenance request not found");
            }

            // Update fields if provided
            if (!string.IsNullOrEmpty(request.Title))
                existingRequest.Title = request.Title;

            if (!string.IsNullOrEmpty(request.Category))
                existingRequest.Category = request.Category;

            if (!string.IsNullOrEmpty(request.Description))
                existingRequest.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Priority))
                existingRequest.Priority = request.Priority;

            if (!string.IsNullOrEmpty(request.Status))
                existingRequest.Status = request.Status;

            if (request.Location != null)
                existingRequest.Location = request.Location;

            if (request.Notes != null)
                existingRequest.Notes = request.Notes;

            if (request.ScheduledDate.HasValue)
                existingRequest.ScheduledDate = request.ScheduledDate.Value;

            existingRequest.UpdatedAt = DateTime.UtcNow;

            _context.MaintenanceRequests.Update(existingRequest);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Maintenance request updated: {RequestId}", requestId);

            // Notify about status change if status was updated
            if (!string.IsNullOrEmpty(request.Status))
            {
                await _notificationService.NotifyStatusUpdateAsync(existingRequest);
            }

            return (true, "Maintenance request updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating maintenance request {RequestId}", requestId);
            return (false, "An error occurred while updating the request");
        }
    }

    /// <summary>
    /// Update request status (admin)
    /// </summary>
    public async Task<(bool Success, string? Message)> UpdateStatusAsync(
        int requestId, AdminStatusUpdateRequest request)
    {
        try
        {
            var existingRequest = await _context.MaintenanceRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (existingRequest == null)
            {
                return (false, "Maintenance request not found");
            }

            var oldStatus = existingRequest.Status;
            existingRequest.Status = request.Status;
            existingRequest.UpdatedAt = DateTime.UtcNow;

            // Update timestamps based on status
            if (request.Status == RequestStatus.InProgress && !existingRequest.InProgressAt.HasValue)
            {
                existingRequest.InProgressAt = DateTime.UtcNow;
                if (!existingRequest.FirstResponseAt.HasValue)
                    existingRequest.FirstResponseAt = DateTime.UtcNow;
            }
            else if (request.Status == RequestStatus.Completed)
            {
                existingRequest.CompletedAt = DateTime.UtcNow;
            }

            if (request.Notes != null)
                existingRequest.Notes = request.Notes;

            if (request.ScheduledDate.HasValue)
                existingRequest.ScheduledDate = request.ScheduledDate.Value;

            if (request.AssignedToUserId.HasValue)
                existingRequest.AssignedToUserId = request.AssignedToUserId.Value;

            _context.MaintenanceRequests.Update(existingRequest);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Request {RequestId} status updated from {OldStatus} to {NewStatus}", 
                requestId, oldStatus, request.Status);

            await _notificationService.NotifyStatusUpdateAsync(existingRequest);

            return (true, "Status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating request status {RequestId}", requestId);
            return (false, "An error occurred while updating status");
        }
    }

    /// <summary>
    /// Cancel a maintenance request
    /// </summary>
    public async Task<(bool Success, string? Message)> CancelRequestAsync(int requestId, int userId)
    {
        try
        {
            var request = await _context.MaintenanceRequests.FindAsync(requestId);
            if (request == null)
            {
                return (false, "Maintenance request not found");
            }

            // Check if user owns the request or is admin
            var user = await _context.Users.FindAsync(userId);
            if (request.UserId != userId && user?.Role != UserRole.Admin)
            {
                return (false, "You are not authorized to cancel this request");
            }

            if (!request.CanBeCancelled())
            {
                return (false, "This request cannot be cancelled in its current status");
            }

            request.Status = RequestStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;

            _context.MaintenanceRequests.Update(request);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Request {RequestId} cancelled by user {UserId}", requestId, userId);

            return (true, "Request cancelled successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling request {RequestId}", requestId);
            return (false, "An error occurred while cancelling the request");
        }
    }

    /// <summary>
    /// Submit feedback for a completed request
    /// </summary>
    public async Task<(bool Success, string? Message)> SubmitFeedbackAsync(
        int requestId, SubmitFeedbackRequest request)
    {
        try
        {
            var maintenanceRequest = await _context.MaintenanceRequests.FindAsync(requestId);
            if (maintenanceRequest == null)
            {
                return (false, "Maintenance request not found");
            }

            if (!maintenanceRequest.IsCompleted())
            {
                return (false, "Feedback can only be submitted for completed requests");
            }

            maintenanceRequest.Rating = request.Rating;
            maintenanceRequest.Feedback = request.Feedback;
            maintenanceRequest.UpdatedAt = DateTime.UtcNow;

            _context.MaintenanceRequests.Update(maintenanceRequest);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Feedback submitted for request {RequestId}", requestId);

            return (true, "Thank you for your feedback!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting feedback for request {RequestId}", requestId);
            return (false, "An error occurred while submitting feedback");
        }
    }

    /// <summary>
    /// Get request statistics (admin)
    /// </summary>
    public async Task<RequestStatistics> GetStatisticsAsync()
    {
        var allRequests = await _context.MaintenanceRequests.ToListAsync();
        var completedRequests = allRequests.Where(r => r.Status == RequestStatus.Completed && r.CompletedAt.HasValue).ToList();

        var stats = new RequestStatistics
        {
            TotalRequests = allRequests.Count,
            PendingRequests = allRequests.Count(r => r.Status == RequestStatus.Pending),
            InProgressRequests = allRequests.Count(r => r.Status == RequestStatus.InProgress),
            CompletedRequests = completedRequests.Count,
            CancelledRequests = allRequests.Count(r => r.Status == RequestStatus.Cancelled),
            CriticalPriorityRequests = allRequests.Count(r => r.Priority == RequestPriority.Critical && r.IsActive()),
            HighPriorityRequests = allRequests.Count(r => r.Priority == RequestPriority.High && r.IsActive()),
            
            RequestsByCategory = allRequests
                .GroupBy(r => r.Category)
                .ToDictionary(g => g.Key, g => g.Count()),
            
            RequestsByStatus = allRequests
                .GroupBy(r => r.Status)
                .ToDictionary(g => g.Key, g => g.Count()),
            
            RequestsByPriority = allRequests
                .GroupBy(r => r.Priority)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        // Calculate average resolution time
        if (completedRequests.Any())
        {
            var avgTime = completedRequests
                .Where(r => r.GetResolutionTime().HasValue)
                .Select(r => r.GetResolutionTime()!.Value.TotalHours)
                .DefaultIfEmpty(0)
                .Average();
            
            stats.AverageResolutionTimeHours = Math.Round(avgTime, 2);
        }

        // Calculate monthly trend
        var last6Months = Enumerable.Range(0, 6)
            .Select(i => DateTime.UtcNow.AddMonths(-i))
            .OrderBy(d => d)
            .Select(month => new MonthlyRequestCount
            {
                Month = month.ToString("MMM yyyy"),
                Count = allRequests.Count(r => 
                    r.CreatedAt.Year == month.Year && 
                    r.CreatedAt.Month == month.Month)
            })
            .ToList();

        stats.MonthlyTrend = last6Months;

        return stats;
    }

    /// <summary>
    /// Apply sorting to query
    /// </summary>
    private IQueryable<MaintenanceRequest> ApplySorting(
        IQueryable<MaintenanceRequest> query, string sortBy, string sortOrder)
    {
        return sortBy.ToLower() switch
        {
            "title" => sortOrder == "asc" 
                ? query.OrderBy(r => r.Title) 
                : query.OrderByDescending(r => r.Title),
            "priority" => sortOrder == "asc"
                ? query.OrderBy(r => r.Priority)
                : query.OrderByDescending(r => r.Priority),
            "status" => sortOrder == "asc"
                ? query.OrderBy(r => r.Status)
                : query.OrderByDescending(r => r.Status),
            "category" => sortOrder == "asc"
                ? query.OrderBy(r => r.Category)
                : query.OrderByDescending(r => r.Category),
            "createdat" => sortOrder == "asc"
                ? query.OrderBy(r => r.CreatedAt)
                : query.OrderByDescending(r => r.CreatedAt),
            "updatedat" => sortOrder == "asc"
                ? query.OrderBy(r => r.UpdatedAt)
                : query.OrderByDescending(r => r.UpdatedAt),
            _ => sortOrder == "asc"
                ? query.OrderBy(r => r.CreatedAt)
                : query.OrderByDescending(r => r.CreatedAt)
        };
    }

    /// <summary>
    /// Map entity to response DTO
    /// </summary>
    private MaintenanceRequestResponse MapToResponse(MaintenanceRequest request)
    {
        return new MaintenanceRequestResponse
        {
            Id = request.Id,
            UserId = request.UserId,
            UserName = request.User?.FullName ?? "Unknown",
            UserEmail = request.User?.Email ?? "Unknown",
            Title = request.Title,
            Category = request.Category,
            Description = request.Description,
            Priority = request.Priority,
            Status = request.Status,
            Location = request.Location,
            ImageUrl = request.ImageUrl,
            Notes = request.Notes,
            ScheduledDate = request.ScheduledDate,
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt,
            CompletedAt = request.CompletedAt,
            AssignedToUserName = request.AssignedToUser?.FullName,
            Rating = request.Rating,
            Feedback = request.Feedback,
            IsActive = request.IsActive
        };
    }
}

