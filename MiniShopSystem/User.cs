using System;

namespace MiniShopSystem
{
    /// <summary>
    /// Base class representing a system user with encapsulated identity fields
    /// and polymorphic behavior for displaying role details.
    /// </summary>
    public class User
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;

        public int Id { get; protected set; }
        public string Role { get; protected set; } = "User";

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("First name cannot be empty.", nameof(FirstName));
                _firstName = value.Trim();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Last name cannot be empty.", nameof(LastName));
                _lastName = value.Trim();
            }
        }

        // Login name and password follow the system rule: FirstName / LastName
        public string LoginName => FirstName;
        public string Password => LastName;
        public string FullName => $"{FirstName} {LastName}";

        public User(int id, string firstName, string lastName, string role = "User")
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Role = role;
        }

        /// <summary>
        /// Polymorphic method overridden by derived user roles to describe access and identity.
        /// </summary>
        public virtual string ShowInformation()
        {
            return $"[{Role}] {FullName} (ID: {Id}, Login: {LoginName}) — Standard user access.";
        }
    }
}