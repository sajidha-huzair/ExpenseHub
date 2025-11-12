# Expense Management System - Client

React frontend application for the Expense Management System with role-based access control.

## Features

- **User Authentication** - Login and registration with JWT tokens
- **Role-Based Access** - Manager, Employee, and Finance roles with different permissions
- **Expense Management** - Add, view, and delete expenses
- **Reports & Analytics** - Visual reports with charts (Pie chart, Bar chart)
- **Responsive Design** - Built with Tailwind CSS
- **Real-time Filtering** - Filter expenses by date range and category

## Tech Stack

- **React 18** - UI Framework
- **React Router** - Navigation
- **Tailwind CSS** - Styling
- **Axios** - HTTP Client
- **Recharts** - Data visualization
- **Vite** - Build tool

## Prerequisites

- Node.js 16+ and npm
- Running ExpenseManagementAPI server on http://localhost:5000

## Installation

1. Install dependencies:
```bash
npm install
```

2. Create a `.env` file (optional):
```env
VITE_API_URL=http://localhost:5000/api
```

3. Start the development server:
```bash
npm run dev
```

The application will be available at http://localhost:3000

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build

## Project Structure

```
src/
├── components/        # Reusable components
│   ├── Layout.jsx
│   ├── Sidebar.jsx
│   └── ProtectedRoute.jsx
├── context/          # React Context
│   └── AuthContext.jsx
├── pages/            # Page components
│   ├── Login.jsx
│   ├── Register.jsx
│   ├── Dashboard.jsx
│   ├── AddExpense.jsx
│   ├── ExpenseHistory.jsx
│   ├── Reports.jsx
│   └── Profile.jsx
├── services/         # API services
│   └── api.js
└── App.jsx          # Main app component
```

## User Roles

### Employee
- Add personal expenses
- View expense history
- View personal reports
- Manage profile

### Manager
- All Employee permissions
- View all users' expenses
- Manage users
- Manage categories

### Finance
- All Manager permissions
- Advanced reporting
- Financial analytics

## Default Test Users

After running the server migrations, you can test with:

```
Email: admin@example.com
Password: Admin123
Role: Manager
```

## API Integration

The client connects to the backend API at `http://localhost:5000/api` by default. This can be configured in `vite.config.js` or via environment variables.

## Building for Production

```bash
npm run build
```

The build output will be in the `dist/` directory.

## Deployment

The built application can be deployed to:
- Vercel
- Netlify
- Azure Static Web Apps
- Any static hosting service

Make sure to update the API URL in your environment variables for production.
