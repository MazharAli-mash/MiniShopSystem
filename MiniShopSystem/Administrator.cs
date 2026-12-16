namespace MiniShopSystem
{
    /// <summary>
    /// Administrator role inheriting from User with full system management privileges.
    /// </summary>
    public class Administrator : User
    {
        public Administrator(int id, string firstName, string lastName)
            : base(id, firstName, lastName, "Administrator")
        {
        }

        public override string ShowInformation()
        {
            return $"[Administrator] {FullName} (ID: {Id}) — Full access to users, managers, products, pricing, and warehouse.";
        }
    }
}