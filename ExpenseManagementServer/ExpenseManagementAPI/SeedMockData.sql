-- Seed Mock Data Script
-- This script clears existing expenses and adds mock data for demo purposes
-- Run this script after ensuring you have 3 users (Employee, Manager, Finance)

-- Clear existing expenses and budget tracking data (keep users and categories)
DELETE FROM BudgetRequests;
DELETE FROM Expenses;

-- Declare user IDs (automatically finds the first user of each role)
DECLARE @EmployeeId INT = (SELECT TOP 1 UserId FROM Users WHERE Role = 'Employee' ORDER BY UserId);
DECLARE @ManagerId INT = (SELECT TOP 1 UserId FROM Users WHERE Role = 'Manager' ORDER BY UserId);
DECLARE @FinanceId INT = (SELECT TOP 1 UserId FROM Users WHERE Role = 'Finance' ORDER BY UserId);

-- Get category IDs
DECLARE @TravelId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE Name LIKE '%Travel%' ORDER BY CategoryId);
DECLARE @FoodId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE Name LIKE '%Food%' OR Name LIKE '%Meal%' ORDER BY CategoryId);
DECLARE @OfficeId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE Name LIKE '%Office%' OR Name LIKE '%Supplies%' ORDER BY CategoryId);
DECLARE @MeetingId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE Name LIKE '%Meeting%' OR Name LIKE '%Conference%' ORDER BY CategoryId);

-- If categories don't exist, create them
IF @TravelId IS NULL
BEGIN
    INSERT INTO Categories (Name, Description, IsActive) VALUES ('Travel', 'Travel expenses including flights, hotels, and transportation', 1);
    SET @TravelId = SCOPE_IDENTITY();
END

IF @FoodId IS NULL
BEGIN
    INSERT INTO Categories (Name, Description, IsActive) VALUES ('Food & Meals', 'Meals and dining expenses', 1);
    SET @FoodId = SCOPE_IDENTITY();
END

IF @OfficeId IS NULL
BEGIN
    INSERT INTO Categories (Name, Description, IsActive) VALUES ('Office Supplies', 'Office supplies and equipment', 1);
    SET @OfficeId = SCOPE_IDENTITY();
END

IF @MeetingId IS NULL
BEGIN
    INSERT INTO Categories (Name, Description, IsActive) VALUES ('Meetings & Conferences', 'Meeting and conference expenses', 1);
    SET @MeetingId = SCOPE_IDENTITY();
END

-- Set monthly budgets for users
UPDATE Users SET MonthlyBudget = 5000, MonthlyBudgetUsed = 0 WHERE UserId = @EmployeeId;
UPDATE Users SET MonthlyBudget = 10000, MonthlyBudgetUsed = 0 WHERE UserId = @ManagerId;
UPDATE Users SET MonthlyBudget = 15000, MonthlyBudgetUsed = 0 WHERE UserId = @FinanceId;

-- ===== EMPLOYEE MOCK DATA (mix of approved, pending, and rejected) =====

-- Approved expenses for Employee (last month and this month)
INSERT INTO Expenses (UserId, ExpenseDate, CategoryId, Amount, Description, Status, ReceiptUrl, ApprovedByUserId, ApprovedAt, CreatedAt)
VALUES 
-- Last month approved
(@EmployeeId, DATEADD(DAY, -25, GETDATE()), @TravelId, 450.00, 'Client meeting travel to Seattle', 'Approved', NULL, @ManagerId, DATEADD(DAY, -24, GETDATE()), DATEADD(DAY, -25, GETDATE())),
(@EmployeeId, DATEADD(DAY, -20, GETDATE()), @FoodId, 85.50, 'Team lunch with clients', 'Approved', NULL, @ManagerId, DATEADD(DAY, -19, GETDATE()), DATEADD(DAY, -20, GETDATE())),
(@EmployeeId, DATEADD(DAY, -15, GETDATE()), @OfficeId, 125.00, 'Office supplies and stationery', 'Approved', NULL, @ManagerId, DATEADD(DAY, -14, GETDATE()), DATEADD(DAY, -15, GETDATE())),
(@EmployeeId, DATEADD(DAY, -10, GETDATE()), @MeetingId, 200.00, 'Conference registration fee', 'Approved', NULL, @ManagerId, DATEADD(DAY, -9, GETDATE()), DATEADD(DAY, -10, GETDATE())),

-- This month approved
(@EmployeeId, DATEADD(DAY, -5, GETDATE()), @TravelId, 320.00, 'Business trip hotel booking', 'Approved', NULL, @ManagerId, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -5, GETDATE())),
(@EmployeeId, DATEADD(DAY, -3, GETDATE()), @FoodId, 65.00, 'Client dinner meeting', 'Approved', NULL, @ManagerId, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -3, GETDATE())),

-- Pending expenses
(@EmployeeId, DATEADD(DAY, -1, GETDATE()), @OfficeId, 89.99, 'Wireless mouse and keyboard', 'Pending', NULL, NULL, NULL, DATEADD(DAY, -1, GETDATE())),
(@EmployeeId, GETDATE(), @FoodId, 42.50, 'Working lunch with project team', 'Pending', NULL, NULL, NULL, GETDATE()),

-- Rejected expense
(@EmployeeId, DATEADD(DAY, -8, GETDATE()), @TravelId, 150.00, 'Personal trip expenses', 'Rejected', NULL, @ManagerId, DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -8, GETDATE()));

-- ===== MANAGER MOCK DATA (mostly approved, some pending) =====

-- Approved expenses for Manager
INSERT INTO Expenses (UserId, ExpenseDate, CategoryId, Amount, Description, Status, ReceiptUrl, ApprovedByUserId, ApprovedAt, CreatedAt)
VALUES 
-- Last month
(@ManagerId, DATEADD(DAY, -28, GETDATE()), @TravelId, 850.00, 'International client meeting - Flight', 'Approved', NULL, @FinanceId, DATEADD(DAY, -27, GETDATE()), DATEADD(DAY, -28, GETDATE())),
(@ManagerId, DATEADD(DAY, -26, GETDATE()), @TravelId, 600.00, 'Hotel accommodation for 3 nights', 'Approved', NULL, @FinanceId, DATEADD(DAY, -25, GETDATE()), DATEADD(DAY, -26, GETDATE())),
(@ManagerId, DATEADD(DAY, -22, GETDATE()), @FoodId, 145.00, 'Business dinner with partners', 'Approved', NULL, @FinanceId, DATEADD(DAY, -21, GETDATE()), DATEADD(DAY, -22, GETDATE())),
(@ManagerId, DATEADD(DAY, -18, GETDATE()), @MeetingId, 450.00, 'Team building event expenses', 'Approved', NULL, @FinanceId, DATEADD(DAY, -17, GETDATE()), DATEADD(DAY, -18, GETDATE())),
(@ManagerId, DATEADD(DAY, -12, GETDATE()), @OfficeId, 280.00, 'Standing desk and office equipment', 'Approved', NULL, @FinanceId, DATEADD(DAY, -11, GETDATE()), DATEADD(DAY, -12, GETDATE())),

-- This month
(@ManagerId, DATEADD(DAY, -7, GETDATE()), @TravelId, 520.00, 'Regional office visit - Round trip', 'Approved', NULL, @FinanceId, DATEADD(DAY, -6, GETDATE()), DATEADD(DAY, -7, GETDATE())),
(@ManagerId, DATEADD(DAY, -4, GETDATE()), @FoodId, 95.00, 'Stakeholder lunch meeting', 'Approved', NULL, @FinanceId, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, -4, GETDATE())),
(@ManagerId, DATEADD(DAY, -2, GETDATE()), @MeetingId, 350.00, 'Workshop materials and venue', 'Approved', NULL, @FinanceId, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE())),

-- Pending expenses
(@ManagerId, GETDATE(), @TravelId, 720.00, 'Upcoming conference travel booking', 'Pending', NULL, NULL, NULL, GETDATE()),
(@ManagerId, GETDATE(), @OfficeId, 165.00, 'Ergonomic accessories for team', 'Pending', NULL, NULL, NULL, GETDATE());

-- ===== FINANCE MOCK DATA (all approved as finance role) =====

-- Finance user expenses (auto-approved or approved by another finance member)
INSERT INTO Expenses (UserId, ExpenseDate, CategoryId, Amount, Description, Status, ReceiptUrl, ApprovedByUserId, ApprovedAt, CreatedAt)
VALUES 
-- Last month
(@FinanceId, DATEADD(DAY, -29, GETDATE()), @MeetingId, 1200.00, 'Annual finance summit registration', 'Approved', NULL, @FinanceId, DATEADD(DAY, -28, GETDATE()), DATEADD(DAY, -29, GETDATE())),
(@FinanceId, DATEADD(DAY, -24, GETDATE()), @TravelId, 980.00, 'Flight to finance conference', 'Approved', NULL, @FinanceId, DATEADD(DAY, -23, GETDATE()), DATEADD(DAY, -24, GETDATE())),
(@FinanceId, DATEADD(DAY, -23, GETDATE()), @TravelId, 750.00, 'Hotel for conference (5 nights)', 'Approved', NULL, @FinanceId, DATEADD(DAY, -22, GETDATE()), DATEADD(DAY, -23, GETDATE())),
(@FinanceId, DATEADD(DAY, -21, GETDATE()), @FoodId, 180.00, 'Business meals during conference', 'Approved', NULL, @FinanceId, DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, -21, GETDATE())),
(@FinanceId, DATEADD(DAY, -16, GETDATE()), @OfficeId, 320.00, 'Financial software subscription', 'Approved', NULL, @FinanceId, DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -16, GETDATE())),

-- This month
(@FinanceId, DATEADD(DAY, -9, GETDATE()), @MeetingId, 450.00, 'Board meeting catering', 'Approved', NULL, @FinanceId, DATEADD(DAY, -8, GETDATE()), DATEADD(DAY, -9, GETDATE())),
(@FinanceId, DATEADD(DAY, -5, GETDATE()), @OfficeId, 225.00, 'Professional books and resources', 'Approved', NULL, @FinanceId, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -5, GETDATE())),
(@FinanceId, DATEADD(DAY, -2, GETDATE()), @FoodId, 110.00, 'Lunch meeting with auditors', 'Approved', NULL, @FinanceId, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE())),

-- Recent approved
(@FinanceId, GETDATE(), @TravelId, 425.00, 'Local travel for site visits', 'Approved', NULL, @FinanceId, GETDATE(), GETDATE());

-- ===== ADD BUDGET REQUEST SAMPLE (Manager requesting increase) =====

INSERT INTO BudgetRequests (RequesterId, RequestedAmount, Reason, Status, CreatedAt)
VALUES 
(@ManagerId, 12000, 'Need additional budget for Q4 client meetings and team expansion activities. Expected increase in travel and training expenses.', 'Pending', DATEADD(DAY, -2, GETDATE()));

PRINT 'Mock data seeded successfully!';
PRINT 'Employee Expenses: 9 (6 Approved, 2 Pending, 1 Rejected)';
PRINT 'Manager Expenses: 10 (8 Approved, 2 Pending)';
PRINT 'Finance Expenses: 9 (All Approved)';
PRINT 'Budget Request: 1 Pending';
