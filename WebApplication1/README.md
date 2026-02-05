# Maintenance Service Query Web Application

A comprehensive maintenance service management system built with ASP.NET Core Web API, MySQL, and vanilla JavaScript frontend, integrated with Telegram and n8n automation.

## 🏗️ Architecture

```
Frontend (HTML/CSS/JS + Bootstrap 5)
        ↓ HTTP/REST
Backend (ASP.NET Core Web API)
        ↓ Entity Framework Core
Database (MySQL)
        ↓ Webhook/API
n8n Automation (User Configured)
        ↓ Telegram Bot API
Telegram Notifications
```

## ✨ Features

### User Features
- **User Registration & Login** - Secure cookie-based authentication
- **Submit Maintenance Requests** - Easy-to-use forms with categories and priorities
- **Track Request Status** - Real-time status updates
- **View Request History** - Complete history of all submitted requests
- **Submit Feedback** - Rate completed requests

### Admin Features
- **Dashboard** - Overview of all maintenance activities
- **Request Management** - Update status, assign requests
- **User Management** - Activate/deactivate users
- **Statistics & Reports** - Charts and analytics
- **Real-time Notifications** - Telegram integration

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK or later
- MySQL Server 8.0+
- Node.js (optional, for frontend development)
- A code editor (VS Code, Visual Studio, or Rider)

### Backend Setup

1. **Clone or navigate to the project**
   ```bash
   cd Backend/WebApplication1.Api
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure Database Connection**
   
   Edit `appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection_MySQL": "Server=localhost;Database=MaintenanceDB;User=root;Password=YOUR_PASSWORD;Port=3306;SslMode=None;"
   }
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Backend**
   ```bash
   dotnet run
   ```
   
   The API will be available at `http://localhost:5000`

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd Frontend
   ```

2. **Serve with a local server**
   
   Using Python:
   ```bash
   python3 -m http.server 8000
   ```
   
   Or using Node.js with `http-server`:
   ```bash
   npx http-server -p 8000
   ```
   
   Or using VS Code Live Server extension

3. **Access the Application**
   
   Open `http://localhost:8000` in your browser

## 📁 Project Structure

```
WebApplication1/
├── Backend/
│   └── WebApplication1.Api/
│       ├── Controllers/          # API Controllers
│       │   ├── AuthController.cs
│       │   ├── MaintenanceController.cs
│       │   ├── AdminController.cs
│       │   └── WebhookController.cs
│       ├── Models/
│       │   ├── Entities/       # Database Entities
│       │   │   ├── User.cs
│       │   │   ├── MaintenanceRequest.cs
│       │   │   └── Notification.cs
│       │   └── DTOs/           # Data Transfer Objects
│       ├── Services/            # Business Logic
│       │   ├── AuthService.cs
│       │   ├── MaintenanceService.cs
│       │   ├── TelegramService.cs
│       │   └── NotificationService.cs
│       ├── Data/               # Database Context
│       │   └── ApplicationDbContext.cs
│       ├── Configuration/      # App Settings
│       ├── Middleware/         # Custom Middleware
│       ├── Program.cs
│       └── appsettings.json
│
├── Frontend/
│   ├── index.html             # Landing Page
│   ├── pages/
│   │   ├── login.html
│   │   ├── register.html
│   │   ├── dashboard.html
│   │   ├── new-request.html
│   │   ├── my-requests.html
│   │   ├── request-details.html
│   │   ├── admin-dashboard.html
│   │   └── admin-requests.html
│   ├── css/
│   │   └── style.css
│   └── js/
│       ├── api.js             # API Client
│       └── main.js            # Main Application Logic
│
├── Documentation/             # Project Documentation
└── README.md
```

## 🔐 Default Credentials

After running migrations, the default admin account is created:

- **Email:** `admin@maintenance.com`
- **Password:** `Admin@123`

## 📡 API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login user |
| POST | `/api/auth/logout` | Logout user |
| GET | `/api/auth/me` | Get current user |
| PUT | `/api/auth/profile` | Update profile |

### Maintenance Requests
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/maintenance` | Get all requests (admin) |
| GET | `/api/maintenance/my-requests` | Get user's requests |
| GET | `/api/maintenance/{id}` | Get single request |
| POST | `/api/maintenance` | Create request |
| PUT | `/api/maintenance/{id}` | Update request |
| POST | `/api/maintenance/{id}/cancel` | Cancel request |
| POST | `/api/maintenance/{id}/feedback` | Submit feedback |

### Admin
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/admin/users` | Get all users |
| PUT | `/api/admin/users/{id}/status` | Update user status |
| GET | `/api/admin/requests` | Get all requests |
| PUT | `/api/admin/requests/{id}/status` | Update request status |
| GET | `/api/admin/statistics` | Get dashboard stats |

### Webhooks (for n8n)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/webhook/new-request` | New request notification |
| POST | `/api/webhook/status-update` | Status change notification |
| POST | `/api/webhook/notification-log` | Log notification |

## 🔧 Configuration

### Telegram Setup

1. Create a Telegram bot via @BotFather
2. Get your Bot Token
3. Create a group for maintenance notifications
4. Get the group Chat ID
5. Update `appsettings.json`:
   ```json
   "TelegramSettings": {
     "BotToken": "YOUR_BOT_TOKEN",
     "ChatId": "YOUR_CHAT_ID",
     "EnableNotifications": true
   }
   ```

### n8n Integration

1. Install and configure n8n
2. Create webhooks in n8n pointing to:
   - `POST http://localhost:5000/api/webhook/new-request`
   - `POST http://localhost:5000/api/webhook/status-update`
3. Configure workflows to handle notifications

Update `appsettings.json`:
```json
"N8nSettings": {
  "WebhookUrl": "http://localhost:5678/webhook/",
  "Enabled": true
}
```

## 🗃️ Database Schema

### Users Table
- `Id` (Primary Key)
- `FullName`
- `Email` (Unique)
- `PasswordHash`
- `Role` (User/Admin)
- `PhoneNumber`
- `Address`
- `CreatedAt`
- `IsActive`

### MaintenanceRequests Table
- `Id` (Primary Key)
- `UserId` (Foreign Key)
- `Title`
- `Category` (Electrical, Plumbing, HVAC, etc.)
- `Description`
- `Priority` (Low, Medium, High, Critical)
- `Status` (Pending, InProgress, Completed, etc.)
- `Location`
- `ImageUrl`
- `Notes`
- `CreatedAt`
- `UpdatedAt`
- `CompletedAt`

### Notifications Table
- `Id` (Primary Key)
- `MaintenanceRequestId` (Foreign Key)
- `Channel` (Telegram, Email, etc.)
- `Subject`
- `Message`
- `Status` (Pending, Sent, Failed)
- `SentAt`
- `DeliveryStatus`

## 🧪 Testing

### Run Unit Tests
```bash
dotnet test
```

### Test API Endpoints
Use Swagger UI at `http://localhost:5000/swagger` to test API endpoints.

## 📦 Dependencies

### Backend (NuGet)
- Microsoft.AspNetCore.Mvc.NewtonsoftJson
- Microsoft.EntityFrameworkCore
- Pomelo.EntityFrameworkCore.MySql
- Microsoft.AspNetCore.Authentication.Cookies
- BCrypt.Net-Next
- Serilog.AspNetCore
- Swashbuckle.AspNetCore

### Frontend (CDN)
- Bootstrap 5.3.0
- Font Awesome 6.4.0
- Chart.js (for admin dashboard)

## 🚢 Deployment

### Deploy Backend
1. Publish the API:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
2. Configure your production database
3. Set environment variables
4. Deploy to your hosting provider

### Deploy Frontend
1. Host the `Frontend` folder on any web server
2. Configure CORS on the backend if needed
3. Use HTTPS in production

## 📄 License

This project is open source and available under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

For questions or issues, please open a GitHub issue or contact the project maintainers.

---

**Built with ❤️ using ASP.NET Core, MySQL, and Vanilla JavaScript**

