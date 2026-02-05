using Microsoft.Extensions.DependencyInjection;
using WebApplication1.Api.Data;
using WebApplication1.Api.Models.Entities;
using WebApplication1.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Moq;
using System.Security.Claims;

namespace WebApplication1.Tests.Services
{
    /// <summary>
    /// Unit tests for AuthService
    /// </summary>
    public class AuthServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly Mock<IHttpContextAccessor> _httpContextAccessor;
        private readonly Mock<IAuthenticationService> _authServiceMock;

        public AuthServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;
            
            _context = new ApplicationDbContext(options);
            
            // Setup mock HttpContext
            _httpContextAccessor = new Mock<IHttpContextAccessor>();
            
            var httpContext = new DefaultHttpContext();
            _httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);
            
            // Setup mock authentication service
            _authServiceMock = new Mock<IAuthenticationService>();
            _authServiceMock
                .Setup(x => x.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), 
                    It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()))
                .Returns(Task.CompletedTask);
            
            _authService = new AuthService(_context, _httpContextAccessor.Object);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region Register Tests

        [Fact]
        public async Task Register_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var request = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123",
                PhoneNumber = "1234567890"
            };

            // Act
            var result = await _authService.Register(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.User);
            Assert.Equal("john@test.com", result.User.Email);
            Assert.Equal("John Doe", result.User.FullName);
            Assert.Equal("User", result.User.Role);
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_ShouldFail()
        {
            // Arrange
            var request1 = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            var request2 = new RegisterRequest
            {
                FullName = "Jane Doe",
                Email = "john@test.com", // Same email
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            // Act
            var result1 = await _authService.Register(request1);
            var result2 = await _authService.Register(request2);

            // Assert
            Assert.True(result1.Success);
            Assert.False(result2.Success);
            Assert.Contains("Email already registered", result2.Message);
        }

        [Fact]
        public async Task Register_WithMismatchedPasswords_ShouldFail()
        {
            // Arrange
            var request = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "DifferentPassword"
            };

            // Act
            var result = await _authService.Register(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Passwords do not match", result.Message);
        }

        [Fact]
        public async Task Register_WithInvalidEmail_ShouldFail()
        {
            // Arrange
            var request = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "invalid-email",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            // Act
            var result = await _authService.Register(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Invalid email", result.Message);
        }

        [Fact]
        public async Task Register_WithEmptyName_ShouldFail()
        {
            // Arrange
            var request = new RegisterRequest
            {
                FullName = "",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };

            // Act
            var result = await _authService.Register(request);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Full name is required", result.Message);
        }

        #endregion

        #region Login Tests

        [Fact]
        public async Task Login_WithValidCredentials_ShouldSucceed()
        {
            // Arrange
            var registerRequest = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };
            await _authService.Register(registerRequest);

            var loginRequest = new LoginRequest
            {
                Email = "john@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _authService.Login(loginRequest);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.User);
            Assert.Equal("john@test.com", result.User.Email);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ShouldFail()
        {
            // Arrange
            var registerRequest = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };
            await _authService.Register(registerRequest);

            var loginRequest = new LoginRequest
            {
                Email = "john@test.com",
                Password = "WrongPassword"
            };

            // Act
            var result = await _authService.Login(loginRequest);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Invalid password", result.Message);
        }

        [Fact]
        public async Task Login_WithNonexistentEmail_ShouldFail()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Email = "nonexistent@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _authService.Login(loginRequest);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("User not found", result.Message);
        }

        [Fact]
        public async Task Login_WithInactiveUser_ShouldFail()
        {
            // Arrange
            var registerRequest = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };
            await _authService.Register(registerRequest);

            // Deactivate the user
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == "john@test.com");
            user!.IsActive = false;
            await _context.SaveChangesAsync();

            var loginRequest = new LoginRequest
            {
                Email = "john@test.com",
                Password = "Password123"
            };

            // Act
            var result = await _authService.Login(loginRequest);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Account is deactivated", result.Message);
        }

        #endregion

        #region GetUserById Tests

        [Fact]
        public async Task GetUserById_WithValidId_ShouldReturnUser()
        {
            // Arrange
            var registerRequest = new RegisterRequest
            {
                FullName = "John Doe",
                Email = "john@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            };
            await _authService.Register(registerRequest);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == "john@test.com");

            // Act
            var result = await _authService.GetUserById(user!.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("john@test.com", result!.Email);
        }

        [Fact]
        public async Task GetUserById_WithInvalidId_ShouldReturnNull()
        {
            // Act
            var result = await _authService.GetUserById(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAllUsers Tests

        [Fact]
        public async Task GetAllUsers_ShouldReturnAllUsers()
        {
            // Arrange
            await _authService.Register(new RegisterRequest
            {
                FullName = "User 1",
                Email = "user1@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            });

            await _authService.Register(new RegisterRequest
            {
                FullName = "User 2",
                Email = "user2@test.com",
                Password = "Password123",
                ConfirmPassword = "Password123"
            });

            // Act
            var result = await _authService.GetAllUsers();

            // Assert
            Assert.Equal(2, result.Count);
        }

        #endregion
    }
}

