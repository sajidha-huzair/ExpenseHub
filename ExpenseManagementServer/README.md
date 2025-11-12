# Expense Management System - Server (API)

## Tech Stack
- **.NET 9.0** - ASP.NET Core Web API
- **Entity Framework Core 9.0** - ORM with SQL Server
- **JWT Authentication** - Secure token-based authentication
- **BCrypt.Net** - Password hashing
- **Swagger/OpenAPI** - API documentation

## Architecture
- **3-Tier Architecture**: Controllers → Services → Data Layer
- **Role-Based Access Control**: Manager, Employee, Finance
- **RESTful API** design

## Project Structure
```
ExpenseManagementAPI/
├── Controllers/          # API endpoints
│   ├── AuthController.cs        # Login/Register
│   ├── ExpensesController.cs    # Expense CRUD & Dashboard
│   ├── CategoriesController.cs  # Category list
│   └── UsersController.cs       # User profile management
├── Models/              # Data models
│   ├── User.cs
│   ├── Expense.cs
│   ├── Category.cs
│   └── DTOs/           # Data Transfer Objects
├── Services/           # Business logic
│   ├── TokenService.cs
│   └── ExpenseService.cs
├── Data/
│   └── ApplicationDbContext.cs
└── Program.cs          # Application configuration
```

## Features

### Authentication & Authorization
- User registration with role assignment
- JWT token-based authentication
- Role-based access control (Manager, Employee, Finance)

### Expense Management
- Create, Read, Update, Delete expenses
- Expense approval workflow (Pending/Approved/Rejected)
- Filter by date range, category, status
- Dashboard with expense summaries

### User Roles
- **Employee**: Manage own expenses, view personal dashboard
- **Manager**: View all expenses, approve/reject, access all reports
- **Finance**: View all expenses, approve/reject, financial reports

### API Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

#### Expenses
- `GET /api/expenses` - Get expenses (filtered by role)
- `GET /api/expenses/{id}` - Get expense by ID
- `POST /api/expenses` - Create new expense
- `PUT /api/expenses/{id}` - Update expense
- `DELETE /api/expenses/{id}` - Delete expense
- `PATCH /api/expenses/{id}/status` - Update status (Manager/Finance only)
- `GET /api/expenses/dashboard` - Get dashboard data

#### Categories
- `GET /api/categories` - Get all active categories

#### Users
- `GET /api/users/profile` - Get current user profile
- `PUT /api/users/profile` - Update profile
- `GET /api/users/all` - Get all users (Manager/Finance only)

## Setup Instructions

### Prerequisites
- .NET 9.0 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

### Installation

1. **Navigate to the API project**
   ```bash
   cd ExpenseManagementServer/ExpenseManagementAPI
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string** (if needed)
   
   Edit `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ExpenseManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
   }
   ```

4. **Create database and run migrations**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access Swagger UI**
   
   Open browser: `https://localhost:7XXX/swagger` (port number will be displayed in console)

### Database Seeding

The application automatically seeds the following categories:
- Food
- Travel
- Utilities
- Entertainment
- Healthcare
- Office Supplies
- Other

### Test Users

Create test users via `/api/auth/register` endpoint:

**Manager:**
```json
{
  "name": "John Manager",
  "email": "manager@test.com",
  "password": "Manager123!",
  "role": "Manager",
  "monthlyBudget": 10000
}
```

**Employee:**
```json
{
  "name": "Jane Employee",
  "email": "employee@test.com",
  "password": "Employee123!",
  "role": "Employee",
  "monthlyBudget": 5000
}
```

**Finance:**
```json
{
  "name": "Bob Finance",
  "email": "finance@test.com",
  "password": "Finance123!",
  "role": "Finance",
  "monthlyBudget": 15000
}
```

## Configuration

### JWT Settings

Edit `appsettings.json` to customize JWT settings:
```json
"Jwt": {
  "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "ExpenseManagementAPI",
  "Audience": "ExpenseManagementClient"
}
```

### CORS

CORS is configured to allow all origins in development. Update `Program.cs` for production:
```csharp
policy.WithOrigins("https://yourdomain.com")
      .AllowAnyMethod()
      .AllowAnyHeader();
```

## Development

### Adding New Migrations
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Building for Production
```bash
dotnet publish -c Release
```

## API Testing

Use Swagger UI at `/swagger` or tools like:
- **Postman**
- **Insomnia**
- **cURL**

Example request with authentication:
```bash
curl -X GET "https://localhost:7XXX/api/expenses" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Security Features
- Password hashing with BCrypt
- JWT token expiration (8 hours)
- Role-based authorization
- HTTPS enforcement
- SQL injection protection via EF Core

## Future Enhancements
- File upload for receipts
- Email notifications
- Export to PDF/Excel
- Advanced reporting
- Budget alerts
- Multi-currency support

## License
MIT License
