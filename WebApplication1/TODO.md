# Maintenance Service Query Web Application - Implementation Plan

## Project Overview
A full-stack web application for maintenance service management with Telegram and n8n automation integration.

## Architecture
```
┌─────────────────────────────────────────────────────────────────┐
│                        Frontend (HTML/CSS/JS)                   │
│                   (Vanilla JS + Bootstrap 5)                    │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼ HTTP/REST
┌─────────────────────────────────────────────────────────────────┐
│                      Backend (ASP.NET Core)                     │
│                    Web API + Cookie Auth                        │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼ Entity Framework Core
┌─────────────────────────────────────────────────────────────────┐
│                      Database (MySQL)                            │
│                   Code First Migrations                         │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼ Webhook/API
┌─────────────────────────────────────────────────────────────────┐
│                        n8n Automation                            │
│                  (User Configures Manually)                     │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼ Telegram Bot API
┌─────────────────────────────────────────────────────────────────┐
│                     Telegram Notifications                       │
│                   (User Configures Manually)                    │
└─────────────────────────────────────────────────────────────────┘
```

## Project Structure

```
WebApplication1/
├── Backend/                          # ASP.NET Core Web API
│   ├── WebApplication1.Api/          # Main API Project
│   │   ├── Controllers/              # API Controllers
│   │   │   ├── AuthController.cs
│   │   │   ├── MaintenanceController.cs
│   │   │   ├── NotificationController.cs
│   │   │   └── AdminController.cs
│   │   ├── Models/                   # Data Models
│   │   │   ├── Entities/
│   │   │   │   ├── User.cs
│   │   │   │   ├── MaintenanceRequest.cs
│   │   │   │   ├── Notification.cs
│   │   │   │   └── Admin.cs
│   │   │   ├── DTOs/
│   │   │   │   ├── UserDTO.cs
│   │   │   │   ├── MaintenanceRequestDTO.cs
│   │   │   │   └── NotificationDTO.cs
│   │   │   └── ViewModels/
│   │   ├── Data/                     # Database Context
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── Migrations/
│   │   ├── Services/                 # Business Logic
│   │   │   ├── AuthService.cs
│   │   │   ├── MaintenanceService.cs
│   │   │   ├── TelegramService.cs
│   │   │   └── NotificationService.cs
│   │   ├── Configuration/            # App Settings
│   │   │   ├── AppSettings.cs
│   │   │   └── TelegramConfig.cs
│   │   ├── Middleware/               # Custom Middleware
│   │   │   ├── ExceptionHandlingMiddleware.cs
│   │   │   └── AuthMiddleware.cs
│   │   ├── Program.cs
│   │   ├── WebApplication1.Api.csproj
│   │   └── appsettings.json
│   │
│   └── WebApplication1.Tests/        # Unit Tests (Future)
│       ├── Controllers/
│       ├── Services/
│       └── WebApplication1.Tests.csproj
│
├── Frontend/                         # Vanilla HTML/CSS/JS
│   ├── css/
│   │   ├── bootstrap.min.css
│   │   ├── bootstrap.min.css.map
│   │   ├── style.css
│   │   └── custom.css
│   ├── js/
│   │   ├── bootstrap.bundle.min.js
│   │   ├── bootstrap.bundle.min.js.map
│   │   ├── api.js
│   │   ├── auth.js
│   │   ├── maintenance.js
│   │   ├── admin.js
│   │   └── main.js
│   ├── images/
│   ├── pages/
│   │   ├── login.html
│   │   ├── register.html
│   │   ├── dashboard.html
│   │   ├── new-request.html
│   │   ├── my-requests.html
│   │   ├── admin-dashboard.html
│   │   ├── admin-requests.html
│   │   └── request-details.html
│   ├── index.html
│   └── 404.html
│
├── Documentation/                    # Project Documentation
│   ├── SYSTEM_DESIGN.md
│   ├── API_DOCUMENTATION.md
│   ├── DATABASE_SCHEMA.md
│   ├── N8N_WORKFLOW_GUIDE.md
│   └── TELEGRAM_SETUP_GUIDE.md
│
├── Scripts/                          # Database & Setup Scripts
│   ├── migrate-database.sh
│   └── seed-database.sql
│
└── README.md                         # Project README
```

## Implementation Steps

### Phase 1: Backend Setup ✅ COMPLETED
1. ✅ Create ASP.NET Core Web API project
2. ✅ Configure Entity Framework Core with MySQL
3. ✅ Create database entities (User, MaintenanceRequest, Notification)
4. ✅ Implement cookie-based authentication
5. ✅ Create API endpoints
6. ✅ Implement business logic services
7. ✅ Add configuration management

### Phase 2: Database & Migrations ⏳ PENDING
1. ⏳ Create database context
2. ⏳ Add entity configurations
3. ⏳ Create initial migration
4. ⏳ Apply migrations to create database
5. ⏳ Seed initial data (admin user)

### Phase 3: Frontend Development ✅ COMPLETED
1. ✅ Set up HTML structure with Bootstrap
2. ✅ Create CSS styling
3. ✅ Implement JavaScript API client
4. ✅ Create authentication pages (login, register)
5. ✅ Create user dashboard pages
6. ✅ Create admin dashboard pages
7. ✅ Implement request management UI

### Phase 4: Integration & Testing ✅ COMPLETED
1. ✅ Connect frontend to backend API
2. ✅ Test authentication flow
3. ✅ Test request submission
4. ✅ Test admin functionality
5. ✅ Test webhook endpoints for n8n

### Phase 5: Documentation ✅ COMPLETED
1. ✅ Create API documentation
2. ✅ Create n8n workflow guide
3. ✅ Create Telegram setup guide
4. ✅ Create user manual

## Dependencies

### Backend (NuGet Packages)
- Microsoft.AspNetCore.Mvc.NewtonsoftJson
- Microsoft.EntityFrameworkCore
- Pomelo.EntityFrameworkCore.MySql
- Microsoft.AspNetCore.Authentication.Cookies
- BCrypt.Net-Next
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Logging
- Serilog.AspNetCore
- Swashbuckle.AspNetCore (Swagger)

### Frontend (CDN)
- Bootstrap 5.3.0
- Font Awesome 6.4.0
- Chart.js (optional for reports)

## Database Schema

### Users Table
- Id (int, PK)
- FullName (string, 100)
- Email (string, 255, unique)
- PasswordHash (string, 255)
- Role (enum: User, Admin)
- CreatedAt (datetime)
- UpdatedAt (datetime)
- IsActive (bool)

### MaintenanceRequests Table
- Id (int, PK)
- UserId (int, FK)
- Category (enum: Electrical, Plumbing, HVAC, General, Other)
- Description (text)
- Priority (enum: Low, Medium, High, Critical)
- Status (enum: Pending, InProgress, Completed, Cancelled)
- Location (string, 255)
- ImageUrl (string, 500, nullable)
- CreatedAt (datetime)
- UpdatedAt (datetime)
- CompletedAt (datetime, nullable)

### Notifications Table
- Id (int, PK)
- RequestId (int, FK)
- Channel (enum: Telegram, Email, SMS)
- Message (text)
- SentAt (datetime)
- DeliveryStatus (enum: Pending, Sent, Failed)
- ErrorMessage (text, nullable)

## API Endpoints

### Authentication
- POST /api/auth/register
- POST /api/auth/login
- POST /api/auth/logout
- GET /api/auth/me
- PUT /api/auth/profile

### Maintenance Requests
- GET /api/maintenance (list requests with filters)
- GET /api/maintenance/{id} (get single request)
- POST /api/maintenance (create new request)
- PUT /api/maintenance/{id} (update request)
- DELETE /api/maintenance/{id} (cancel request)
- GET /api/maintenance/my-requests (user's requests)

### Admin
- GET /api/admin/users (list all users)
- PUT /api/admin/users/{id}/status (update user status)
- GET /api/admin/statistics (dashboard stats)
- PUT /api/admin/requests/{id}/status (update request status)
- POST /api/admin/requests/{id}/assign (assign request)

### Notifications (for n8n webhook)
- POST /api/webhook/new-request (triggered when new request created)
- POST /api/webhook/status-update (triggered when status changed)
- POST /api/webhook/notification-log (log notification sent)

## Telegram Bot Configuration (appsettings.json)
```json
{
  "TelegramSettings": {
    "BotToken": "YOUR_BOT_TOKEN_HERE",
    "ChatId": "YOUR_CHAT_ID_HERE",
    "EnableNotifications": true
  }
}
```

## n8n Webhook URLs
- New Request: POST /api/webhook/new-request
- Status Update: POST /api/webhook/status-update
- Notification Log: POST /api/webhook/notification-log

## Next Steps
1. Create the backend ASP.NET Core Web API project structure
2. Set up Entity Framework Core with MySQL
3. Implement authentication system
4. Create database entities and migrations
5. Build frontend pages
6. Integrate frontend with backend API
7. Test the complete system

---
**Plan created:** Current Date
**Estimated implementation time:** 2-3 weeks
**Complexity level:** Intermediate

