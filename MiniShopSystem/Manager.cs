namespace MiniShopSystem
{
    /// <summary>
    /// Manager role inheriting from User with permissions scoped to an assigned product group.
    /// </summary>
    public class Manager : User
    {
        public int? AssignedGroupId { get; private set; }

        public Manager(int id, string firstName, string lastName, int? assignedGroupId)
            : base(id, firstName, lastName, "Manager")
        {
            AssignedGroupId = assignedGroupId;
        }

        public override string ShowInformation()
        {
            string groupLabel = AssignedGroupId.HasValue ? $"Group #{AssignedGroupId.Value}" : "All Groups";
            return $"[Manager] {FullName} (ID: {Id}) — Manages assigned products, discounts, and offers ({groupLabel}).";
        }
    }
}