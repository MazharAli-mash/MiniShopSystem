namespace MiniShopSystem
{
    /// <summary>
    /// Customer (User) role inheriting from User for browsing products and managing a shopping cart.
    /// </summary>
    public class Customer : User
    {
        public Customer(int id, string firstName, string lastName)
            : base(id, firstName, lastName, "User")
        {
        }

        public override string ShowInformation()
        {
            return $"[User / Customer] {FullName} (ID: {Id}) — Can browse products, filter items, and manage shopping cart.";
        }
    }
}