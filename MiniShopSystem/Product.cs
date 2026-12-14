namespace MiniShopSystem
{
    // Represents a single product item in the shop
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}