using Microsoft.EntityFrameworkCore;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.Entities;
using WebApplication1.Api.Services;

namespace WebApplication1.Tests.Services
{
    /// <summary>
    /// Unit tests for MaintenanceService
    /// </summary>
    public class MaintenanceServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly MaintenanceService _maintenanceService;

        public MaintenanceServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;
            
            _context = new ApplicationDbContext(options);
            _maintenanceService = new MaintenanceService(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region CreateRequest Tests

        [Fact]
        public async Task CreateRequest_WithValidData_ShouldCreateRequest()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new CreateMaintenanceRequestDTO
            {
                UserId = user.Id,
                Title = "Leaky Faucet",
                Category = "Plumbing",
                Priority = "Medium",
                Description = "Kitchen faucet is leaking",
                Location = "Kitchen"
            };

            // Act
            var result = await _maintenanceService.CreateRequest(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal("Leaky Faucet", result.Data.Title);
            Assert.Equal("Plumbing", result.Data.Category);
            Assert.Equal("Pending", result.Data.Status);
        }

        [Fact]
        public async Task CreateRequest_WithInvalidUser_ShouldFail()
        {
            // Arrange
            var request = new CreateMaintenanceRequestDTO
            {
                UserId = 999, // Non-existent user
                Title = "Leaky Faucet",
                Category = "Plumbing",
                Priority = "Medium",
                Description = "Kitchen faucet is leaking"
            };

            // Act
            var result = await _maintenanceService.CreateRequest(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("User not found", result.Message);
        }

        [Fact]
        public async Task CreateRequest_WithInvalidCategory_ShouldFail()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new CreateMaintenanceRequestDTO
            {
                UserId = user.Id,
                Title = "Test Request",
                Category = "InvalidCategory",
                Priority = "Medium",
                Description = "Test description"
            };

            // Act
            var result = await _maintenanceService.CreateRequest(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Invalid category", result.Message);
        }

        [Fact]
        public async Task CreateRequest_WithEmptyTitle_ShouldFail()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new CreateMaintenanceRequestDTO
            {
                UserId = user.Id,
                Title = "",
                Category = "Plumbing",
                Priority = "Medium",
                Description = "Test description"
            };

            // Act
            var result = await _maintenanceService.CreateRequest(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Title is required", result.Message);
        }

        #endregion

        #region GetRequestById Tests

        [Fact]
        public async Task GetRequestById_WithValidId_ShouldReturnRequest()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var maintenanceRequest = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Leaky Faucet",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Kitchen faucet is leaking",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(maintenanceRequest);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.GetRequestById(maintenanceRequest.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Leaky Faucet", result!.Title);
            Assert.Equal("Plumbing", result.Category);
        }

        [Fact]
        public async Task GetRequestById_WithInvalidId_ShouldReturnNull()
        {
            // Act
            var result = await _maintenanceService.GetRequestById(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetUserRequests Tests

        [Fact]
        public async Task GetUserRequests_ShouldReturnUserRequests()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request1 = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Request 1",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Description 1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var request2 = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Request 2",
                Category = "Electrical",
                Priority = "High",
                Status = "Completed",
                Description = "Description 2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.MaintenanceRequests.AddRange(request1, request2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.GetUserRequests(user.Id);

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetUserRequests_WithNoRequests_ShouldReturnEmptyList()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.GetUserRequests(user.Id);

            // Assert
            Assert.Empty(result);
        }

        #endregion

        #region GetAllRequests Tests

        [Fact]
        public async Task GetAllRequests_ShouldReturnAllRequests()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request1 = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Request 1",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Description 1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var request2 = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Request 2",
                Category = "Electrical",
                Priority = "High",
                Status = "Completed",
                Description = "Description 2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.MaintenanceRequests.AddRange(request1, request2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.GetAllRequests();

            // Assert
            Assert.Equal(2, result.Count);
        }

        #endregion

        #region CancelRequest Tests

        [Fact]
        public async Task CancelRequest_WithValidId_ShouldCancelRequest()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Request to Cancel",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.CancelRequest(request.Id);

            // Assert
            Assert.True(result.Success);
            var updatedRequest = await _context.MaintenanceRequests.FindAsync(request.Id);
            Assert.Equal("Cancelled", updatedRequest!.Status);
        }

        [Fact]
        public async Task CancelRequest_WithCompletedRequest_ShouldFail()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Completed Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Completed",
                Description = "Description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.CancelRequest(request.Id);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Cannot cancel", result.Message);
        }

        #endregion

        #region SubmitFeedback Tests

        [Fact]
        public async Task SubmitFeedback_WithValidData_ShouldAddFeedback()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Completed Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Completed",
                Description = "Description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            await _context.SaveChangesAsync();

            var feedback = new FeedbackDTO
            {
                Rating = 5,
                Feedback = "Great service!"
            };

            // Act
            var result = await _maintenanceService.SubmitFeedback(request.Id, feedback);

            // Assert
            Assert.True(result.Success);
            var updatedRequest = await _context.MaintenanceRequests.FindAsync(request.Id);
            Assert.Equal(5, updatedRequest!.Rating);
            Assert.Equal("Great service!", updatedRequest.Feedback);
        }

        #endregion

        #region Statistics Tests

        [Fact]
        public async Task GetStatistics_ShouldReturnCorrectStats()
        {
            // Arrange
            var user = new User
            {
                FullName = "John Doe",
                Email = "john@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var requests = new[]
            {
                new MaintenanceRequest
                {
                    UserId = user.Id,
                    Title = "Request 1",
                    Category = "Plumbing",
                    Priority = "Medium",
                    Status = "Pending",
                    Description = "Description 1",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new MaintenanceRequest
                {
                    UserId = user.Id,
                    Title = "Request 2",
                    Category = "Electrical",
                    Priority = "High",
                    Status = "InProgress",
                    Description = "Description 2",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new MaintenanceRequest
                {
                    UserId = user.Id,
                    Title = "Request 3",
                    Category = "Plumbing",
                    Priority = "Critical",
                    Status = "Completed",
                    Description = "Description 3",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow
                }
            };

            _context.MaintenanceRequests.AddRange(requests);
            await _context.SaveChangesAsync();

            // Act
            var result = await _maintenanceService.GetStatistics();

            // Assert
            Assert.Equal(3, result.TotalRequests);
            Assert.Equal(1, result.PendingRequests);
            Assert.Equal(1, result.InProgressRequests);
            Assert.Equal(1, result.CompletedRequests);
        }

        #endregion
    }
}

