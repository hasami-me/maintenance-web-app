using System.Text;
using System.Text.Json;
using WebApplication1.Api.Configuration;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.Entities;
using Microsoft.Extensions.Options;

namespace WebApplication1.Api.Services;

/// <summary>
/// Service for handling notifications
/// </summary>
public class NotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly TelegramService _telegramService;
    private readonly N8nSettings _n8nSettings;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        ApplicationDbContext context,
        TelegramService telegramService,
        IOptions<N8nSettings> n8nSettings,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _telegramService = telegramService;
        _n8nSettings = n8nSettings.Value;
        _logger = logger;
    }

    /// <summary>
    /// Notify about a new maintenance request
    /// </summary>
    public async Task NotifyNewRequestAsync(MaintenanceRequest request)
    {
        try
        {
            var message = FormatNewRequestMessage(request);
            
            // Send Telegram notification
            await _telegramService.SendMessageAsync(message);
            
            // Log notification
            await LogNotificationAsync(request.Id, NotificationChannel.Telegram, message, "Telegram");
            
            // Trigger n8n webhook if enabled
            await TriggerN8nWebhookAsync("new-request", request);
            
            _logger.LogInformation("New request notification sent for Request {RequestId}", request.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending new request notification for Request {RequestId}", request.Id);
        }
    }

    /// <summary>
    /// Notify about status update
    /// </summary>
    public async Task NotifyStatusUpdateAsync(MaintenanceRequest request)
    {
        try
        {
            var message = FormatStatusUpdateMessage(request);
            
            // Send Telegram notification
            await _telegramService.SendMessageAsync(message);
            
            // Log notification
            await LogNotificationAsync(request.Id, NotificationChannel.Telegram, message, "Telegram");
            
            // Trigger n8n webhook if enabled
            await TriggerN8nWebhookAsync("status-update", request);
            
            _logger.LogInformation("Status update notification sent for Request {RequestId}", request.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending status update notification for Request {RequestId}", request.Id);
        }
    }

    /// <summary>
    /// Send custom notification
    /// </summary>
    public async Task<(bool Success, string? Message)> SendCustomNotificationAsync(
        int? requestId, string subject, string message, string channel)
    {
        try
        {
            var notification = new Notification
            {
                MaintenanceRequestId = requestId,
                Channel = channel,
                Subject = subject,
                Message = message,
                Status = NotificationStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _context.Notifications.AddAsync(notification);

            switch (channel.ToLower())
            {
                case "telegram":
                    var success = await _telegramService.SendMessageAsync(message);
                    if (success)
                    {
                        notification.MarkAsSent();
                    }
                    else
                    {
                        notification.MarkAsFailed("Telegram send failed");
                    }
                    break;
                    
                default:
                    notification.Status = NotificationStatus.Queued;
                    break;
            }

            await _context.SaveChangesAsync();

            return (notification.Status == NotificationStatus.Sent, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending custom notification");
            return (false, "Failed to send notification");
        }
    }

    /// <summary>
    /// Get notification history for a request
    /// </summary>
    public async Task<List<Notification>> GetRequestNotificationsAsync(int requestId)
    {
        return await _context.Notifications
            .Where(n => n.MaintenanceRequestId == requestId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get recent notifications
    /// </summary>
    public async Task<List<Notification>> GetRecentNotificationsAsync(int count = 50)
    {
        return await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// Log a notification to the database
    /// </summary>
    private async Task LogNotificationAsync(
        int? requestId, string channel, string message, string recipient)
    {
        var notification = new Notification
        {
            MaintenanceRequestId = requestId,
            Channel = channel,
            Subject = "Maintenance Request Notification",
            Message = message,
            Status = NotificationStatus.Sent,
            Recipient = recipient,
            SentAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Trigger n8n webhook
    /// </summary>
    private async Task TriggerN8nWebhookAsync(string triggerType, MaintenanceRequest request)
    {
        if (!_n8nSettings.Enabled || string.IsNullOrEmpty(_n8nSettings.WebhookUrl))
        {
            return;
        }

        try
        {
            var payload = new
            {
                trigger = triggerType,
                requestId = request.Id,
                title = request.Title,
                category = request.Category,
                priority = request.Priority,
                status = request.Status,
                userId = request.UserId,
                description = request.Description,
                location = request.Location,
                createdAt = request.CreatedAt
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(10);
            
            var webhookUrl = $"{_n8nSettings.WebhookUrl.TrimEnd('/')}/{triggerType}";
            var response = await httpClient.PostAsync(webhookUrl, content);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("n8n webhook triggered successfully for {TriggerType}", triggerType);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("n8n webhook returned {StatusCode}: {Content}", 
                    response.StatusCode, errorContent);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error triggering n8n webhook for {TriggerType}", triggerType);
        }
    }

    /// <summary>
    /// Format new request message
    /// </summary>
    private string FormatNewRequestMessage(MaintenanceRequest request)
    {
        return $"""
            🔔 **New Maintenance Request**
            
            📋 **Request ID:** #{request.Id}
            👤 **Submitted by:** {request.User?.FullName ?? "Unknown"}
            📧 **Email:** {request.User?.Email ?? "Unknown"}
            
            📝 **Title:** {request.Title}
            🏷️ **Category:** {request.Category}
            ⚡ **Priority:** {request.Priority}
            📍 **Location:** {request.Location ?? "Not specified"}
            
            📖 **Description:**
            {request.Description}
            
            ⏰ **Submitted:** {request.CreatedAt:yyyy-MM-dd HH:mm}
            """;
    }

    /// <summary>
    /// Format status update message
    /// </summary>
    private string FormatStatusUpdateMessage(MaintenanceRequest request)
    {
        var statusEmoji = request.Status switch
        {
            RequestStatus.Pending => "⏳",
            RequestStatus.InProgress => "🔄",
            RequestStatus.Completed => "✅",
            RequestStatus.Cancelled => "❌",
            RequestStatus.Rejected => "⛔",
            _ => "📌"
        };

        return $"""
            📣 **Request Status Update**
            
            📋 **Request ID:** #{request.Id}
            📝 **Title:** {request.Title}
            
            {statusEmoji} **Status:** {request.Status}
            ⚡ **Priority:** {request.Priority}
            
            📍 **Location:** {request.Location ?? "Not specified"}
            ⏰ **Last Updated:** {request.UpdatedAt:yyyy-MM-dd HH:mm}
            
            📝 **Notes:** {request.Notes ?? "No additional notes"}
            """;
    }
}

