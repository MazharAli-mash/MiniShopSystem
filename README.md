# MiniShopSystem

A C# Windows Forms desktop application built on .NET 10.0 for managing shop inventory and system roles using Object-Oriented Programming (OOP) principles.

## Features
- **Inventory Management (CRUD):** Add, view, update, and remove shop products with input validation and live grid updates.
- **Role-Based Architecture:** Models system users (`User`, `Administrator`, `Manager`) and product entities (`Product`, `Inventory`).
- **OOP Principles Demonstrated:**
  - **Encapsulation:** Private fields and controlled property/method access across domain classes.
  - **Inheritance:** Specialized role classes (`Administrator`, `Manager`) extending the base `User` class.
  - **Polymorphism:** Overridden system management behavior (`ManageSystem`) invoked through role instances.

## Project Structure
- `Form1.cs` — Main Windows Forms UI and event handlers (`Add`, `Edit`, `Delete`, `Refresh`, `Clear`, `Status`).
- `User.cs` — Base user model.
- `Administrator.cs` / `Manager.cs` — Derived user roles with overridden management operations.
- `Product.cs` — Product data model.
- `Inventory.cs` — Collection and CRUD logic for shop items.

## How to Run
1. Clone the repository:
   ```bash
   git clone [https://github.com/MazharAli-mash/MiniShopSystem.git](https://github.com/MazharAli-mash/MiniShopSystem.git)
