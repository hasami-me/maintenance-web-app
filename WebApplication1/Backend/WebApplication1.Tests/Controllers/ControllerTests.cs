using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using WebApplication1.Api.Controllers;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.Entities;
using WebApplication1.Api.Services;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace WebApplication1.Tests.Controllers
{
    /// <summary>
    /// Unit tests for AuthController
    /// </summary>
    public class AuthControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthController _controller;
        private readonly Mock<IHttpContextAccessor> _httpContextAccessor;

        public AuthControllerTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;
            
            _context = new ApplicationDbContext(options);
            _httpContextAccessor = new Mock<IHttpContextAccessor>();
            
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Scheme = "https";
            _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

            _controller = new AuthController(_context, _httpContextAccessor.Object);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region Register Tests

        [Fact]
        public async Task Register_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var request = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            // Act
            var result = await _controller.Register(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponse>(okResult.Value);
            Assert.True(response.Success);
        }

        [Fact]
        public async Task Register_WithInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Email", "Email is required");

            var request = new RegisterRequest
            {
                FullName = "John Doe",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            // Act
            var result = await _controller.Register(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Login Tests

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsOkResult()
        {
            // Arrange - First register
            var registerRequest = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };
            await _controller.Register(registerRequest);

            // Now login
            var loginRequest = new LoginRequest
            {
                Email = "john@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponse>(okResult.Value);
            Assert.True(response.Success);
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Email = "nonexistent@test.com",
                Password = "WrongPassword"
            };

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var response = Assert.IsType<AuthResponse>(unauthorizedResult.Value);
            Assert.False(response.Success);
        }

        #endregion

        #region Me Tests

        [Fact]
        public async Task Me_WithNoUser_ReturnsUnauthorized()
        {
            // Act
            var result = await _controller.Me();

            // Assert
            Assert.IsType<UnauthorizedResult>(result);
        }

        #endregion

        #region Logout Tests

        [Fact]
        public async Task Logout_ReturnsOkResult()
        {
            // Act
            var result = await _controller.Logout();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion
    }

    /// <summary>
    /// Unit tests for MaintenanceController
    /// </summary>
    public class MaintenanceControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly MaintenanceController _controller;

        public MaintenanceControllerTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;
            
            _context = new ApplicationDbContext(options);
            
            var user = new User
            {
                FullName = "Test User",
                Email = "test@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            var service = new MaintenanceService(_context);
            _controller = new MaintenanceController(service);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private int GetTestUserId()
        {
            return _context.Users.First().Id;
        }

        #region GetMyRequests Tests

        [Fact]
        public async Task GetMyRequests_WithValidUser_ReturnsRequests()
        {
            // Arrange
            var userId = GetTestUserId();
            var request = new MaintenanceRequest
            {
                UserId = userId,
                Title = "Test Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Test description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            _context.SaveChanges();

            // Act
            var result = await _controller.GetMyRequests(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<List<MaintenanceRequest>>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Single(response.Data);
        }

        #endregion

        #region GetRequest Tests

        [Fact]
        public async Task GetRequest_WithValidId_ReturnsRequest()
        {
            // Arrange
            var userId = GetTestUserId();
            var request = new MaintenanceRequest
            {
                UserId = userId,
                Title = "Test Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Test description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            _context.SaveChanges();

            // Act
            var result = await _controller.GetRequest(request.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<MaintenanceRequest>>(okResult.Value);
            Assert.True(response.Success);
            Assert.NotNull(response.Data);
        }

        [Fact]
        public async Task GetRequest_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetRequest(999);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<APIResponse<MaintenanceRequest>>(notFoundResult.Value);
            Assert.False(response.Success);
        }

        #endregion

        #region CreateRequest Tests

        [Fact]
        public async Task CreateRequest_WithValidData_ReturnsCreated()
        {
            // Arrange
            var userId = GetTestUserId();
            var request = new CreateMaintenanceRequestDTO
            {
                UserId = userId,
                Title = "New Request",
                Category = "Electrical",
                Priority = "High",
                Description = "Test description"
            };

            // Act
            var result = await _controller.CreateRequest(request);

            // Assert
            var createdResult = Assert.IsType<CreatedResult>(result);
            var response = Assert.IsType<APIResponse<MaintenanceRequest>>(createdResult.Value);
            Assert.True(response.Success);
            Assert.NotNull(response.Data);
        }

        #endregion

        #region CancelRequest Tests

        [Fact]
        public async Task CancelRequest_WithValidId_ReturnsOk()
        {
            // Arrange
            var userId = GetTestUserId();
            var request = new MaintenanceRequest
            {
                UserId = userId,
                Title = "Request to Cancel",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Test description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(request);
            _context.SaveChanges();

            // Act
            var result = await _controller.CancelRequest(request.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<MaintenanceRequest>>(okResult.Value);
            Assert.True(response.Success);
        }

        #endregion
    }

    /// <summary>
    /// Unit tests for AdminController
    /// </summary>
    public class AdminControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;
            
            _context = new ApplicationDbContext(options);

            var adminUser = new User
            {
                FullName = "Admin User",
                Email = "admin@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            
            var regularUser = new User
            {
                FullName = "Regular User",
                Email = "user@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.AddRange(adminUser, regularUser);
            _context.SaveChanges();

            var service = new AdminService(_context);
            _controller = new AdminController(service);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region GetStatistics Tests

        [Fact]
        public async Task GetStatistics_ReturnsStatistics()
        {
            // Act
            var result = await _controller.GetStatistics();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<DashboardStatistics>>(okResult.Value);
            Assert.True(response.Success);
            Assert.NotNull(response.Data);
        }

        #endregion

        #region GetAllUsers Tests

        [Fact]
        public async Task GetAllUsers_ReturnsAllUsers()
        {
            // Act
            var result = await _controller.GetAllUsers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<List<User>>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(2, response.Data.Count);
        }

        #endregion

        #region UpdateUserStatus Tests

        [Fact]
        public async Task UpdateUserStatus_WithValidId_ReturnsOk()
        {
            // Arrange
            var user = _context.Users.First(u => u.Role == "User");

            // Act
            var result = await _controller.UpdateUserStatus(user.Id, false);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<User>>(okResult.Value);
            Assert.True(response.Success);
            Assert.False(response.Data.IsActive);
        }

        #endregion

        #region UpdateRequestStatus Tests

        [Fact]
        public async Task UpdateRequestStatus_WithValidData_ReturnsOk()
        {
            // Arrange
            var user = _context.Users.First(u => u.Role == "User");
            var maintenanceRequest = new MaintenanceRequest
            {
                UserId = user.Id,
                Title = "Test Request",
                Category = "Plumbing",
                Priority = "Medium",
                Status = "Pending",
                Description = "Test description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.MaintenanceRequests.Add(maintenanceRequest);
            _context.SaveChanges();

            var updateDto = new UpdateStatusDTO
            {
                Status = "InProgress",
                Notes = "Started working"
            };

            // Act
            var result = await _controller.UpdateRequestStatus(maintenanceRequest.Id, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<APIResponse<MaintenanceRequest>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal("InProgress", response.Data.Status);
        }

        #endregion
    }
}

