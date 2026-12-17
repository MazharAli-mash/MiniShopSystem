# MiniShopSystem

A multi-role retail and warehouse management desktop application built with **C#**, **.NET**, **Windows Forms**, and **SQLite**, developed as part of Object-Oriented Programming coursework at Vilnius University of Applied Sciences (VIKO).

## Key Features

* **Role-Based Access Control (RBAC):** Dedicated Windows Forms interfaces and permissions for **Administrators**, **Managers**, and **Customers** (`User`).
* **Deterministic Auto-Credentials:** New and seeded accounts follow the automatic rule `LoginName = FirstName` and `Password = LastName`.
* **Object-Oriented Domain Model:**
  * **User Hierarchy:** Abstract `User` base class extended by `Administrator`, `Manager` (with optional `AssignedGroupId`), and `Customer`.
  * **Product Pricing Hierarchy:** `Product` base pricing with `PromotionalProduct` overriding price/information behavior to preview promotional offers.
* **Repository Pattern:** `IDataRepository` abstraction implemented by `SqliteDataRepository` using parameterized SQL commands (`SqliteParameter`) and explicit transactions.
* **Relational SQLite Persistence:** Five normalized tables (`Users`, `ProductGroups`, `Products`, `WarehouseStock`, and `CartItems`) with foreign key enforcement (`PRAGMA foreign_keys = ON`) and cascading deletes.
* **DPI-Aware Windows Forms UI:** Built with `AutoScaleMode.Dpi`, `TableLayoutPanel`, and `FlowLayoutPanel` containers to prevent layout clipping across display scaling settings.

## Default Seeded Accounts

When the database is initialized on first run (against an empty `Users` table), three default accounts are seeded:

| Role | First Name | Last Name | Login Name | Password | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Administrator** | `Mazhar` | `Awan` | `Mazhar` | `Awan` | Full product, warehouse stock, and user management |
| **Manager** | `John` | `Doe` | `John` | `Doe` | Assigned to Group `#1` (`Electronics`) for pricing & promo previews |
| **Customer (`User`)** | `Jack` | `Reacher` | `Jack` | `Reacher` | Catalog browsing, stock validation, and persistent shopping cart |

## Project Structure

* `Program.cs` — Application entry point; initializes SQLite database and launches `LoginForm`.
* `IDataRepository.cs` — Repository interface defining authentication, user registration, catalog/stock CRUD, and cart operations.
* `SqliteDataRepository.cs` — SQLite implementation handling schema creation, seeding, transactions, parameterized queries, and persistence.
* `User.cs`, `Administrator.cs`, `Manager.cs`, `Customer.cs` — Role domain classes.
* `Product.cs` — Product domain model and pricing/promotional logic.
* `LoginForm.cs` — Sign-in and auto-login registration screen.
* `AdminForm.cs` — Administrator inventory, warehouse stock, and user account management workspace.
* `ManagerForm.cs` — Manager category filtering, price/discount updates, and promotional offer calculator.
* `CustomerForm.cs` — Customer catalog search/filtering, stock-checked cart additions, and checkout/cart persistence.

## Running the Application

1. Open the solution (`MiniShopSystem.slnx`) in **Visual Studio**.
2. Restore NuGet packages (including `Microsoft.Data.Sqlite`) and build the project (**Ctrl+Shift+B**).
3. Run with **F5**. On first launch, `minishopsystem.db` is created in the build output folder (`bin\Debug\<target-framework>\`) and populated with default seed data.
   * *Note:* If an older `minishopsystem.db` file already exists in the output folder from earlier runs, delete it before starting so the database re-seeds with the current accounts.

## Academic Context

* **Institution:** Vilnius University of Applied Sciences (VIKO), Faculty of Electronics and Informatics
* **Programme & Group:** Software Engineering, Group `PI25E`
* **Author:** Muhammad Mazhar Ali Awan
* **Lecturer:** V. Liubinas
