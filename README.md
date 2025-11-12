# Expense Management System

A full-stack expense management application with role-based access control, built with .NET Core Web API and React with Tailwind CSS.

## 🏗️ Architecture

### Backend (ExpenseManagementServer)
- **Framework**: ASP.NET Core 9.0 Web API
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT Bearer Tokens
- **Architecture**: 3-tier (Controllers, Services, Data Access)

### Frontend (ExpenseManagementClient)
- **Framework**: React 18 with Vite
- **Styling**: Tailwind CSS
- **Routing**: React Router v6
- **HTTP Client**: Axios
- **Charts**: Recharts

## 👥 User Roles

### Employee
- Add personal expenses
- View personal expense history
- Generate personal reports
- Manage profile

### Manager
- All Employee permissions
- View all users' expenses
- Manage users
- Manage expense categories
- View team reports

### Finance
- All Manager permissions
- Advanced financial analytics
- Export reports (PDF/CSV)
- Budget management

## 🚀 Getting Started

### Prerequisites

- .NET 9.0 SDK
- Node.js 16+ and npm
- SQL Server or SQL Server Express
- Visual Studio 2022 or VS Code

### Backend Setup

1. Navigate to the server directory:
```bash
cd ExpenseManagementServer/ExpenseManagementAPI
```

2. Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ExpenseManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

3. Install Entity Framework tools (if not already installed):
```bash
dotnet tool install --global dotnet-ef
```

4. Create and apply database migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. Run the API:
```bash
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

### Frontend Setup

1. Navigate to the client directory:
```bash
cd ExpenseManagementClient
```

2. Install dependencies (already done):
```bash
npm install
```

3. Create a `.env` file (optional):
```env
VITE_API_URL=http://localhost:5000/api
```

4. Start the development server:
```bash
npm run dev
```

The application will be available at `http://localhost:3000`

## 📁 Project Structure

```
Expense management system/
├── ExpenseManagementServer/
│   └── ExpenseManagementAPI/
│       ├── Controllers/          # API endpoints
│       │   ├── AuthController.cs
│       │   ├── ExpensesController.cs
│       │   ├── CategoriesController.cs
│       │   └── UsersController.cs
│       ├── Models/               # Data models
│       │   ├── User.cs
│       │   ├── Expense.cs
│       │   ├── Category.cs
│       │   └── DTOs/
│       ├── Services/             # Business logic
│       │   ├── TokenService.cs
│       │   └── ExpenseService.cs
│       ├── Data/                 # Database context
│       │   └── ApplicationDbContext.cs
│       └── Program.cs            # App configuration
│
└── ExpenseManagementClient/
    ├── src/
    │   ├── components/           # Reusable components
    │   │   ├── Layout.jsx
    │   │   ├── Sidebar.jsx
    │   │   └── ProtectedRoute.jsx
    │   ├── context/              # React Context
    │   │   └── AuthContext.jsx
    │   ├── pages/                # Page components
    │   │   ├── Login.jsx
    │   │   ├── Register.jsx
    │   │   ├── Dashboard.jsx
    │   │   ├── AddExpense.jsx
    │   │   ├── ExpenseHistory.jsx
    │   │   ├── Reports.jsx
    │   │   └── Profile.jsx
    │   ├── services/             # API services
    │   │   └── api.js
    │   ├── App.jsx
    │   └── main.jsx
    ├── package.json
    └── tailwind.config.js
```

## 🔑 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

### Expenses
- `GET /api/expenses` - Get all expenses (with filters)
- `GET /api/expenses/{id}` - Get expense by ID
- `POST /api/expenses` - Create new expense
- `PUT /api/expenses/{id}` - Update expense
- `DELETE /api/expenses/{id}` - Delete expense
- `GET /api/expenses/range` - Get expenses by date range

### Categories
- `GET /api/categories` - Get all categories
- `POST /api/categories` - Create category (Manager/Finance only)
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

### Users
- `GET /api/users` - Get all users (Manager/Finance only)
- `GET /api/users/{id}` - Get user by ID
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Reports
- `GET /api/reports/by-category` - Expenses grouped by category
- `GET /api/reports/monthly` - Monthly expense summary
- `GET /api/reports/user/{userId}` - User-specific expenses

## 🎨 UI Features

### Login Page
- Email/password authentication
- Remember me option
- Link to registration

### Dashboard
- Welcome message with user name
- Summary cards (Total Expenses, Monthly Expenses, Transaction Count)
- Recent expenses table
- Quick navigation to all features

### Add Expense Page
- Date picker (defaults to today)
- Category dropdown
- Amount input
- Optional description
- Save/Cancel buttons

### Expense History
- Filterable table (date range, category)
- Edit/Delete actions
- Total amount summary
- Pagination support

### Reports Page
- Pie chart for expenses by category
- Bar chart for monthly trends
- Category breakdown table
- Date range filter
- Export options (future enhancement)

### Profile & Settings
- View/edit user information
- Change password
- Logout functionality

## 🔐 Security Features

- JWT token-based authentication
- Password hashing with BCrypt
- Role-based authorization
- Protected API endpoints
- Secure HTTP-only cookies option
- CORS configuration

## 🛠️ Development

### Running Tests
```bash
# Backend
cd ExpenseManagementServer/ExpenseManagementAPI
dotnet test

# Frontend
cd ExpenseManagementClient
npm test
```

### Building for Production

#### Backend
```bash
cd ExpenseManagementServer/ExpenseManagementAPI
dotnet publish -c Release
```

#### Frontend
```bash
cd ExpenseManagementClient
npm run build
```

## 📝 Default Categories

The system comes with pre-configured expense categories:
- Food & Dining
- Transportation
- Utilities
- Healthcare
- Entertainment
- Shopping
- Travel
- Education
- Other

## 🚧 Future Enhancements

- [ ] Budget tracking and alerts
- [ ] Receipt upload functionality
- [ ] Email notifications
- [ ] Multi-currency support
- [ ] Recurring expenses
- [ ] Export to PDF/Excel
- [ ] Mobile application
- [ ] Two-factor authentication
- [ ] Advanced analytics dashboard

## 📄 License

This project is for educational purposes.

## 👤 Author

Created as part of a full-stack development demonstration.

---

## Quick Start Commands

### Terminal 1 (Backend)
```bash
cd "ExpenseManagementServer/ExpenseManagementAPI"
dotnet run
```

### Terminal 2 (Frontend)
```bash
cd ExpenseManagementClient
npm run dev
```

Then open your browser to `http://localhost:3000` and start managing expenses! 🎉
