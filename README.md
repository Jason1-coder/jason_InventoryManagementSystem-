# 📦 Inventory Management System

A CLI-based Inventory Management System built with **C# (.NET 8)** using Object-Oriented Programming principles.

## 🚀 Features

| Feature | Description |
|---|---|
| ✅ Add Category | Create named product categories |
| ✅ Add Supplier | Register suppliers with contact info |
| ✅ Add Product | Add products linked to a category and supplier |
| ✅ View Products | Display all products in a formatted table |
| ✅ Search Products | Find products by name, description, or ID |
| ✅ Update Product | Edit product details (name, price, category, etc.) |
| ✅ Delete Product | Remove a product with confirmation |
| ✅ Restock | Add stock to any product |
| ✅ Deduct Stock | Reduce stock with low-stock alerts |
| ✅ Transaction History | View a full audit trail of all changes |
| ✅ Low Stock Report | Identify products at or below threshold |
| ✅ Inventory Value | Compute total value of all stock |

## 🏗️ Project Structure

```
InventoryManagementSystem/
├── Models/
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── Product.cs
│   ├── User.cs
│   └── TransactionRecord.cs
├── Services/
│   ├── InventoryService.cs
│   └── AuthService.cs
├── Helpers/
│   └── ConsoleHelper.cs
├── Program.cs
└── InventoryManagementSystem.csproj
```

## 🧱 OOP Concepts Used

- **Classes & Objects** — All entities modeled as classes
- **Encapsulation** — Private backing fields with public properties
- **Access Modifiers** — `private`, `public`, `internal`, `readonly`
- **Constructors** — All models use parameterized constructors
- **Properties** — Getters/setters with validation logic
- **Methods** — Service methods for all CRUD operations
- **Exception Handling** — `try-catch` blocks throughout

## 🔐 Default Login Credentials

| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | `admin`  | `admin123` |
| Staff | `staff`  | `staff123` |

## ▶️ How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Steps
```bash
git clone https://github.com/YOUR_USERNAME/InventoryManagementSystem.git
cd InventoryManagementSystem
dotnet run
```

## 📋 Sample Data

On startup, the system seeds the following demo data:

**Categories:** Electronics, Office Supplies, Food & Beverage  
**Suppliers:** TechCorp, OfficeWorld, FreshGoods  
**Products:** USB-C Cable, Wireless Mouse, Ballpen, Bond Paper, Mineral Water

## 📚 Technologies

- Language: **C# 12**
- Framework: **.NET 8**
- Storage: **In-memory `List<T>`** (no database)
- UI: **Console (CLI)**

---
*Submitted for Object-Oriented Programming Course*
