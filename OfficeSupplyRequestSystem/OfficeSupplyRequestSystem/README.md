# Office Supply Request System
### Windows Forms (.NET Framework 4.7.2) + MySQL

---

## Quick Start

### 1. Database Setup
1. Open **phpMyAdmin** or **MySQL Workbench**
2. Run the script: `database_setup.sql`
3. This creates the database, all tables, and seeds default accounts

### 2. Configure Connection
Open `OfficeSupplyRequestSystem/DatabaseHelper.cs` and update line 14:
```csharp
"Server=localhost;Database=office_supply_db;Uid=root;Pwd=;"
```
Change `Pwd=` to your MySQL root password if you have one set.

### 3. Install NuGet Package
In Visual Studio:
- **Tools → NuGet Package Manager → Package Manager Console**
- Run: `Install-Package MySql.Data -Version 8.0.33`

### 4. Build & Run
- Open `OfficeSupplyRequestSystem.sln` in Visual Studio
- Press **F5** to run

---

## Default Accounts

| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | admin    | admin123  |
| User  | user1    | user123   |

---

## System Structure

```
OfficeSupplyRequestSystem/
├── Program.cs              — Entry point
├── DatabaseHelper.cs       — All MySQL queries
├── LoginForm.cs/.Designer  — Login screen
├── UserModule.cs/.Designer — User CRUD + Request Submit
└── AdminModule.cs/.Designer— Admin Approve/Reject
```

---

## Features

### User Module
- ➕ Add new supply items
- ✏️ Edit existing items
- 🗑 Delete items
- 📤 Submit a request for approval
- 📋 View all your items in a table

### Admin Module
- 📋 View all requests from all users
- ✔️ Approve requests (turns row green)
- ✖️ Reject requests (turns row red)
- Color-coded status: Yellow=Pending, Green=Approved, Red=Rejected

---

## Manual Design Guide
See `MANUAL_DESIGN_GUIDE.txt` for a complete control-by-control
reference if you want to rebuild the UI manually in the Visual Studio
Designer without using the auto-generated Designer.cs files.
