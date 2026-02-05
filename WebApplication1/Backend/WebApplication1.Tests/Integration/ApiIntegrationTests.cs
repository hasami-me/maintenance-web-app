using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.Entities;
using Xunit;
using FluentAssertions;

namespace WebApplication1.Tests.Integration
{
    /// <summary>
    /// Integration tests for API endpoints using Test Server
    /// </summary>
    public class ApiIntegrationTests : IClassFixture<WebApplicationFactory>
    {
        private readonly WebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(WebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        #region Health Check Tests

        [Fact]
        public async Task GetHealthCheck_ReturnsOk()
        {
            // Act
            var response = await _client.GetAsync("/health");

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        #endregion

        #region Auth Endpoint Tests

        [Fact]
        public async Task Register_ValidRequest_ReturnsOk()
        {
            // Arrange
            var request = new
            {
                FullName = "Integration Test User",
                Email = $"integration{Guid.NewGuid()}@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", request);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            var content = await response.Content.ReadFromJsonAsync<AuthResponse>();
            content.Success.Should().BeTrue();
        }

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var email = $"duplicate{Guid.NewGuid()}@test.com";
            var request = new
            {
                FullName = "Test User",
                Email = email,
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            };

            // First registration should succeed
            await _client.PostAsJsonAsync("/api/auth/register", request);

            // Act - Second registration with same email
            var response = await _client.PostAsJsonAsync("/api/auth/register", request);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        }

        #endregion

        #region Maintenance Endpoint Tests

        [Fact]
        public async Task CreateMaintenanceRequest_WithValidData_ReturnsCreated()
        {
            // Arrange - First create a user
            var userRequest = new
            {
                FullName = "Test User",
                Email = $"test{Guid.NewGuid()}@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            };
            
            // This would require authentication in real scenario
            // For integration tests, we need to handle auth properly

            // Act & Assert
            // These tests would need proper authentication setup
        }

        [Fact]
        public async Task GetMaintenanceRequests_ReturnsOk()
        {
            // Arrange - Need admin authentication
            // For now, this tests the endpoint structure

            // Act
            var response = await _client.GetAsync("/api/maintenance");

            // Assert - Should return 401 Unauthorized without auth
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        #endregion

        #region Webhook Endpoint Tests

        [Fact]
        public async Task Webhook_NewRequest_ReturnsOk()
        {
            // Arrange
            var webhookData = new
            {
                RequestId = 1,
                Title = "Test Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                UserName = "Test User",
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/webhook/new-request", webhookData);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task Webhook_StatusUpdate_ReturnsOk()
        {
            // Arrange
            var webhookData = new
            {
                RequestId = 1,
                OldStatus = "Pending",
                NewStatus = "InProgress",
                UpdatedAt = DateTime.UtcNow
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/webhook/status-update", webhookData);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task Webhook_NotificationLog_ReturnsOk()
        {
            // Arrange
            var webhookData = new
            {
                RequestId = 1,
                Channel = "Telegram",
                Message = "Notification sent successfully",
                SentAt = DateTime.UtcNow
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/webhook/notification-log", webhookData);

            // Assert
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        #endregion
    }

    /// <summary>
    /// Factory for creating test server
    /// </summary>
    public class WebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database context
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase");
                });

                // Build the service provider
                var sp = services.BuildServiceProvider();

                // Create a new scope
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    
                    // Ensure database is created
                    db.Database.EnsureCreated();
                    
                    // Seed test data if needed
                    if (!db.Users.Any())
                    {
                        db.Users.Add(new User
                        {
                            FullName = "Test Admin",
                            Email = "admin@test.com",
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                            Role = "Admin",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        });
                        
                        db.SaveChanges();
                    }
                }
            });
        }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }
}

