namespace MiniShopSystem
{
    /// <summary>
    /// Abstraction layer separating data persistence from UI and business logic (Dependency Inversion).
    /// </summary>
    public interface IDataRepository
    {
        // Initializes database schema and seed records if not already present
        void InitializeDatabase();

        // Authentication and user/manager management
        User? AuthenticateUser(string loginName, string password);
        List<UserRecord> GetAllUsers();
        int RegisterUser(string firstName, string lastName, string role, int? assignedGroupId);
        bool DeleteUser(int userId);

        // Product groups and catalog operations
        List<ProductGroupRecord> GetAllProductGroups();
        List<ProductRecord> GetProducts(string? searchText = null, int? groupId = null, decimal? maxPrice = null);
        int AddProduct(string name, int groupId, decimal price, int stockQuantity, decimal discountPercent = 0m);
        bool UpdateProduct(int productId, string name, int groupId, decimal price, decimal discountPercent);
        bool DeleteProduct(int productId);

        // Warehouse and shopping cart operations
        bool UpdateWarehouseStock(int productId, int newQuantity, string locationCode);
        List<CartItemRecord> GetCartItems(int userId);
        bool AddToCart(int userId, int productId, int quantity);
        bool RemoveFromCart(int cartItemId);
        bool ClearCart(int userId);
    }

    // Lightweight data transfer records for database rows
    public record UserRecord(int Id, string FirstName, string LastName, string Role, string LoginName, string Password, int? AssignedGroupId);
    public record ProductGroupRecord(int Id, string Name, string Description);
    public record ProductRecord(int Id, string Name, int GroupId, string GroupName, decimal BasePrice, decimal DiscountPercent, int StockQuantity, string WarehouseLocation);
    public record CartItemRecord(int CartItemId, int UserId, int ProductId, string ProductName, decimal UnitPrice, decimal DiscountPercent, int Quantity);
}