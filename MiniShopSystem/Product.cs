using System;

namespace MiniShopSystem
{
    /// <summary>
    /// Base product entity with encapsulated pricing and discount rules.
    /// </summary>
    public class Product
    {
        private string _name = string.Empty;
        private decimal _basePrice;
        private decimal _discountPercent;

        public int Id { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.", nameof(Name));
                _name = value.Trim();
            }
        }

        public decimal BasePrice
        {
            get => _basePrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Base price cannot be negative.", nameof(BasePrice));
                _basePrice = Math.Round(value, 2);
            }
        }

        public decimal DiscountPercent
        {
            get => _discountPercent;
            set
            {
                if (value < 0 || value > 90)
                    throw new ArgumentException("Discount must be between 0% and 90%.", nameof(DiscountPercent));
                _discountPercent = value;
            }
        }

        public Product(int id, string name, int groupId, string groupName, decimal basePrice, decimal discountPercent = 0m)
        {
            Id = id;
            Name = name;
            GroupId = groupId;
            GroupName = groupName;
            BasePrice = basePrice;
            DiscountPercent = discountPercent;
        }

        /// <summary>
        /// Polymorphic price calculation applying any active discount percentage.
        /// </summary>
        public virtual decimal CalculatePrice(int quantity = 1)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

            decimal discountedUnit = BasePrice * (1m - (DiscountPercent / 100m));
            return Math.Round(discountedUnit * quantity, 2);
        }

        /// <summary>
        /// Polymorphic summary string describing the product and its effective price.
        /// </summary>
        public virtual string ShowInformation()
        {
            return $"{Name} [{GroupName}] — Base: {BasePrice:C}, Discount: {DiscountPercent}%, Final: {CalculatePrice(1):C}";
        }
    }

    /// <summary>
    /// Promotional product subclass overriding CalculatePrice to apply an extra promotional offer.
    /// </summary>
    public class PromotionalProduct : Product
    {
        public decimal ExtraPromoDiscountPercent { get; private set; }

        public PromotionalProduct(
            int id,
            string name,
            int groupId,
            string groupName,
            decimal basePrice,
            decimal discountPercent,
            decimal extraPromoDiscountPercent)
            : base(id, name, groupId, groupName, basePrice, discountPercent)
        {
            if (extraPromoDiscountPercent < 0 || extraPromoDiscountPercent > 50)
                throw new ArgumentException("Promo discount must be between 0% and 50%.", nameof(extraPromoDiscountPercent));
            ExtraPromoDiscountPercent = extraPromoDiscountPercent;
        }

        public override decimal CalculatePrice(int quantity = 1)
        {
            decimal afterStandard = base.CalculatePrice(quantity);
            return Math.Round(afterStandard * (1m - (ExtraPromoDiscountPercent / 100m)), 2);
        }

        public override string ShowInformation()
        {
            return $"{base.ShowInformation()} + Extra Promo: {ExtraPromoDiscountPercent}% -> {CalculatePrice(1):C}";
        }
    }
}