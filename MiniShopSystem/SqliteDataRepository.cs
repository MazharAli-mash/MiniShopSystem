using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace MiniShopSystem
{
    /// <summary>
    /// SQLite implementation of IDataRepository managing schema initialization,
    /// seed data, authentication, CRUD operations, search/filtering, and cart persistence.
    /// </summary>
    public class SqliteDataRepository : IDataRepository
    {
        private readonly string _connectionString;

        public SqliteDataRepository(string dbFileName = "minishopsystem.db")
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, dbFileName);
            _connectionString = $"Data Source={fullPath}";
        }

        private SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return connection;
        }

        public void InitializeDatabase()
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FirstName TEXT NOT NULL,
                        LastName TEXT NOT NULL,
                        Role TEXT NOT NULL CHECK (Role IN ('Administrator', 'Manager', 'User')),
                        LoginName TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        AssignedGroupId INTEGER NULL
                    );

                    CREATE TABLE IF NOT EXISTS ProductGroups (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        Description TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        GroupId INTEGER NOT NULL,
                        BasePrice REAL NOT NULL CHECK (BasePrice >= 0),
                        DiscountPercent REAL NOT NULL DEFAULT 0 CHECK (DiscountPercent >= 0 AND DiscountPercent <= 90),
                        FOREIGN KEY (GroupId) REFERENCES ProductGroups(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS WarehouseStock (
                        ProductId INTEGER PRIMARY KEY,
                        Quantity INTEGER NOT NULL DEFAULT 0 CHECK (Quantity >= 0),
                        Location TEXT NOT NULL DEFAULT 'A1-01',
                        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS CartItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        ProductId INTEGER NOT NULL,
                        Quantity INTEGER NOT NULL CHECK (Quantity > 0),
                        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
                    );
                ";
                cmd.ExecuteNonQuery();
            }

            SeedInitialData(conn, tx);
            tx.Commit();
        }

        private static void SeedInitialData(SqliteConnection conn, SqliteTransaction tx)
        {
            long userCount;
            using (var checkCmd = conn.CreateCommand())
            {
                checkCmd.Transaction = tx;
                checkCmd.CommandText = "SELECT COUNT(*) FROM Users;";
                userCount = (long)(checkCmd.ExecuteScalar() ?? 0L);
            }

            if (userCount > 0)
                return;

            // Default accounts (LoginName = FirstName, Password = LastName)
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Users (FirstName, LastName, Role, LoginName, Password, AssignedGroupId) VALUES
                        ('Mazhar', 'Awan', 'Administrator', 'Mazhar', 'Awan', NULL),
                        ('John', 'Doe', 'Manager', 'John', 'Doe', 1),
                        ('Jack', 'Reacher', 'User', 'Jack', 'Reacher', NULL);
                ";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO ProductGroups (Name, Description) VALUES
                        ('Electronics', 'Chargers, cables, peripherals, and devices'),
                        ('Accessories', 'Notebooks, bags, and everyday items'),
                        ('Groceries', 'Beverages and packaged goods');
                ";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Products (Name, GroupId, BasePrice, DiscountPercent) VALUES
                        ('USB-C Charger', 1, 19.99, 10),
                        ('Wireless Mouse', 1, 24.50, 0),
                        ('Notebook A5', 2, 5.40, 5),
                        ('Green Tea Pack', 3, 4.20, 0);

                    INSERT INTO WarehouseStock (ProductId, Quantity, Location) VALUES
                        (1, 25, 'A1-01'),
                        (2, 18, 'A1-02'),
                        (3, 40, 'B2-04'),
                        (4, 50, 'C1-09');
                ";
                cmd.ExecuteNonQuery();
            }
        }

        public User? AuthenticateUser(string loginName, string password)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, FirstName, LastName, Role, AssignedGroupId
                FROM Users
                WHERE LoginName = $login AND Password = $pass
                LIMIT 1;
            ";
            cmd.Parameters.AddWithValue("$login", loginName.Trim());
            cmd.Parameters.AddWithValue("$pass", password.Trim());

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            int id = reader.GetInt32(0);
            string firstName = reader.GetString(1);
            string lastName = reader.GetString(2);
            string role = reader.GetString(3);
            int? assignedGroupId = reader.IsDBNull(4) ? null : reader.GetInt32(4);

            return role switch
            {
                "Administrator" => new Administrator(id, firstName, lastName),
                "Manager" => new Manager(id, firstName, lastName, assignedGroupId),
                _ => new Customer(id, firstName, lastName)
            };
        }

        public int RegisterUser(string firstName, string lastName, string role = "User", int? assignedGroupId = null)
        {
            string cleanFirst = firstName.Trim();
            string cleanLast = lastName.Trim();

            if (string.IsNullOrWhiteSpace(cleanFirst) || string.IsNullOrWhiteSpace(cleanLast))
                throw new ArgumentException("First name and last name cannot be empty.");

            string normalizedRole = role is "Administrator" or "Manager" or "User" ? role : "User";

            // Auto-generated rule: LoginName = FirstName, Password = LastName
            string loginName = cleanFirst;
            string password = cleanLast;

            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Users (FirstName, LastName, Role, LoginName, Password, AssignedGroupId)
                VALUES ($first, $last, $role, $login, $pass, $groupId);
                SELECT last_insert_rowid();
            ";
            cmd.Parameters.AddWithValue("$first", cleanFirst);
            cmd.Parameters.AddWithValue("$last", cleanLast);
            cmd.Parameters.AddWithValue("$role", normalizedRole);
            cmd.Parameters.AddWithValue("$login", loginName);
            cmd.Parameters.AddWithValue("$pass", password);
            cmd.Parameters.AddWithValue("$groupId", assignedGroupId.HasValue ? assignedGroupId.Value : DBNull.Value);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<UserRecord> GetAllUsers()
        {
            var list = new List<UserRecord>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, FirstName, LastName, Role, LoginName, Password, AssignedGroupId
                FROM Users
                ORDER BY Id;
            ";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new UserRecord(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.IsDBNull(6) ? null : reader.GetInt32(6)));
            }

            return list;
        }

        public bool DeleteUser(int userId)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<ProductGroupRecord> GetAllProductGroups()
        {
            var list = new List<ProductGroupRecord>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Description FROM ProductGroups ORDER BY Id;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductGroupRecord(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2)));
            }

            return list;
        }

        public List<ProductRecord> GetProducts(string? searchQuery = null, int? groupId = null, decimal? maxPrice = null)
        {
            var list = new List<ProductRecord>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT
                    p.Id,
                    p.Name,
                    p.GroupId,
                    g.Name AS GroupName,
                    p.BasePrice,
                    p.DiscountPercent,
                    COALESCE(w.Quantity, 0) AS StockQuantity,
                    COALESCE(w.Location, 'N/A') AS WarehouseLocation
                FROM Products p
                INNER JOIN ProductGroups g ON p.GroupId = g.Id
                LEFT JOIN WarehouseStock w ON p.Id = w.ProductId
                WHERE ($search = '' OR LOWER(p.Name) LIKE '%' || LOWER($search) || '%')
                  AND ($groupId IS NULL OR p.GroupId = $groupId)
                  AND ($maxPrice IS NULL OR p.BasePrice <= $maxPrice)
                ORDER BY p.Id;
            ";

            cmd.Parameters.AddWithValue("$search", (searchQuery ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("$groupId", groupId.HasValue ? groupId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("$maxPrice", maxPrice.HasValue ? (double)maxPrice.Value : DBNull.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductRecord(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetString(3),
                    Convert.ToDecimal(reader.GetDouble(4)),
                    Convert.ToDecimal(reader.GetDouble(5)),
                    reader.GetInt32(6),
                    reader.GetString(7)));
            }

            return list;
        }

        public int AddProduct(string name, int groupId, decimal basePrice, int initialStock, decimal discountPercent)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();

            int newProductId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Products (Name, GroupId, BasePrice, DiscountPercent)
                    VALUES ($name, $groupId, $price, $discount);
                    SELECT last_insert_rowid();
                ";
                cmd.Parameters.AddWithValue("$name", name.Trim());
                cmd.Parameters.AddWithValue("$groupId", groupId);
                cmd.Parameters.AddWithValue("$price", (double)basePrice);
                cmd.Parameters.AddWithValue("$discount", (double)discountPercent);
                newProductId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var stockCmd = conn.CreateCommand())
            {
                stockCmd.Transaction = tx;
                stockCmd.CommandText = @"
                    INSERT INTO WarehouseStock (ProductId, Quantity, Location)
                    VALUES ($pid, $qty, $loc);
                ";
                stockCmd.Parameters.AddWithValue("$pid", newProductId);
                stockCmd.Parameters.AddWithValue("$qty", Math.Max(0, initialStock));
                stockCmd.Parameters.AddWithValue("$loc", "A1-01");
                stockCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return newProductId;
        }

        public bool UpdateProduct(int productId, string name, int groupId, decimal basePrice, decimal discountPercent)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Products
                SET Name = $name,
                    GroupId = $groupId,
                    BasePrice = $price,
                    DiscountPercent = $discount
                WHERE Id = $id;
            ";
            cmd.Parameters.AddWithValue("$id", productId);
            cmd.Parameters.AddWithValue("$name", name.Trim());
            cmd.Parameters.AddWithValue("$groupId", groupId);
            cmd.Parameters.AddWithValue("$price", (double)basePrice);
            cmd.Parameters.AddWithValue("$discount", (double)discountPercent);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteProduct(int productId)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Products WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", productId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateWarehouseStock(int productId, int quantity, string location = "A1-01")
        {
            if (quantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative.", nameof(quantity));

            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO WarehouseStock (ProductId, Quantity, Location)
                VALUES ($pid, $qty, $loc)
                ON CONFLICT(ProductId) DO UPDATE SET
                    Quantity = excluded.Quantity,
                    Location = excluded.Location;
            ";
            cmd.Parameters.AddWithValue("$pid", productId);
            cmd.Parameters.AddWithValue("$qty", quantity);
            cmd.Parameters.AddWithValue("$loc", string.IsNullOrWhiteSpace(location) ? "A1-01" : location.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<CartItemRecord> GetCartItems(int userId)
        {
            var list = new List<CartItemRecord>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    c.Id,
                    c.UserId,
                    p.Id AS ProductId,
                    p.Name AS ProductName,
                    p.BasePrice,
                    p.DiscountPercent,
                    c.Quantity
                FROM CartItems c
                INNER JOIN Products p ON c.ProductId = p.Id
                WHERE c.UserId = $uid
                ORDER BY c.Id;
            ";
            cmd.Parameters.AddWithValue("$uid", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CartItemRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetString(3),
                    Convert.ToDecimal(reader.GetDouble(4)),
                    Convert.ToDecimal(reader.GetDouble(5)),
                    reader.GetInt32(6)));
            }

            return list;
        }

        public bool AddToCart(int userId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

            using var conn = OpenConnection();
            using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = @"
                SELECT Id, Quantity
                FROM CartItems
                WHERE UserId = $uid AND ProductId = $pid
                LIMIT 1;
            ";
            checkCmd.Parameters.AddWithValue("$uid", userId);
            checkCmd.Parameters.AddWithValue("$pid", productId);

            using var reader = checkCmd.ExecuteReader();
            if (reader.Read())
            {
                int cartItemId = reader.GetInt32(0);
                int existingQty = reader.GetInt32(1);
                reader.Close();

                using var updateCmd = conn.CreateCommand();
                updateCmd.CommandText = "UPDATE CartItems SET Quantity = $qty WHERE Id = $id;";
                updateCmd.Parameters.AddWithValue("$qty", existingQty + quantity);
                updateCmd.Parameters.AddWithValue("$id", cartItemId);
                return updateCmd.ExecuteNonQuery() > 0;
            }
            else
            {
                reader.Close();
                using var insertCmd = conn.CreateCommand();
                insertCmd.CommandText = @"
                    INSERT INTO CartItems (UserId, ProductId, Quantity)
                    VALUES ($uid, $pid, $qty);
                ";
                insertCmd.Parameters.AddWithValue("$uid", userId);
                insertCmd.Parameters.AddWithValue("$pid", productId);
                insertCmd.Parameters.AddWithValue("$qty", quantity);
                return insertCmd.ExecuteNonQuery() > 0;
            }
        }

        public bool RemoveFromCart(int cartItemId)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM CartItems WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", cartItemId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ClearCart(int userId)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM CartItems WHERE UserId = $uid;";
            cmd.Parameters.AddWithValue("$uid", userId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}