# Seed Mock Data PowerShell Script
# This script clears existing expenses and adds realistic mock data

Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "Expense Management System - Mock Data Seeder" -ForegroundColor Cyan
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host ""

$scriptPath = Join-Path $PSScriptRoot "ExpenseManagementAPI\SeedMockData.sql"

if (-not (Test-Path $scriptPath)) {
    Write-Host "Error: SQL script not found at $scriptPath" -ForegroundColor Red
    exit 1
}

Write-Host "This script will:" -ForegroundColor Yellow
Write-Host "  1. Clear all existing expenses and budget requests" -ForegroundColor Yellow
Write-Host "  2. Keep your 3 registered users (Employee, Manager, Finance)" -ForegroundColor Yellow
Write-Host "  3. Add realistic mock data for demo purposes" -ForegroundColor Yellow
Write-Host ""
Write-Host "Mock Data to be added:" -ForegroundColor Green
Write-Host "  - Employee: 9 expenses (6 Approved, 2 Pending, 1 Rejected)" -ForegroundColor White
Write-Host "  - Manager: 10 expenses (8 Approved, 2 Pending)" -ForegroundColor White
Write-Host "  - Finance: 9 expenses (All Approved)" -ForegroundColor White
Write-Host "  - 1 Pending budget request from Manager" -ForegroundColor White
Write-Host ""

$confirm = Read-Host "Do you want to continue? (Y/N)"

if ($confirm -ne 'Y' -and $confirm -ne 'y') {
    Write-Host "Operation cancelled." -ForegroundColor Yellow
    exit 0
}

Write-Host ""
Write-Host "Connecting to database..." -ForegroundColor Cyan

try {
    # Read connection string from appsettings.json
    $appsettingsPath = Join-Path $PSScriptRoot "ExpenseManagementAPI\appsettings.json"
    $appsettings = Get-Content $appsettingsPath -Raw | ConvertFrom-Json
    $connectionString = $appsettings.ConnectionStrings.DefaultConnection
    
    Write-Host "Connection string found: $connectionString" -ForegroundColor Green
    Write-Host ""
    
    # Execute SQL script using sqlcmd
    Write-Host "Executing SQL script..." -ForegroundColor Cyan
    
    # Try using SqlServer module first
    if (Get-Module -ListAvailable -Name SqlServer) {
        Import-Module SqlServer
        Invoke-Sqlcmd -ConnectionString $connectionString -InputFile $scriptPath -Verbose
    }
    else {
        # Fallback to sqlcmd.exe
        $server = ($connectionString -split ';' | Where-Object { $_ -like 'Server=*' }) -replace 'Server=', ''
        $database = ($connectionString -split ';' | Where-Object { $_ -like '*Database=*' }) -replace '.*Database=', ''
        
        Write-Host "Using sqlcmd with Server: $server, Database: $database" -ForegroundColor Yellow
        
        sqlcmd -S $server -d $database -E -i $scriptPath
    }
    
    Write-Host ""
    Write-Host "===============================================" -ForegroundColor Green
    Write-Host "Mock data seeded successfully!" -ForegroundColor Green
    Write-Host "===============================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "You can now log in with your existing users:" -ForegroundColor Cyan
    Write-Host "  - Employee user: See pending expenses needing approval" -ForegroundColor White
    Write-Host "  - Manager user: Approve employee expenses, see budget request" -ForegroundColor White
    Write-Host "  - Finance user: Manage all expenses and budget requests" -ForegroundColor White
    Write-Host ""
}
catch {
    Write-Host ""
    Write-Host "Error seeding mock data:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Alternative method:" -ForegroundColor Yellow
    Write-Host "1. Open SQL Server Management Studio (SSMS)" -ForegroundColor White
    Write-Host "2. Connect to your LocalDB instance" -ForegroundColor White
    Write-Host "3. Open the file: $scriptPath" -ForegroundColor White
    Write-Host "4. Execute the script" -ForegroundColor White
    exit 1
}
