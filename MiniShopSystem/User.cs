using System;

namespace MiniShopSystem
{
    // Base class for system users (used for inheritance and polymorphism)
    internal class User
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public User()
        {
            ID = 0;
            Username = string.Empty;
            Password = string.Empty;
        }

        // Checks if the entered password matches the stored one
        public bool VerifyPassword(string password)
        {
            return Password == password;
        }

        // Virtual method so subclasses can define their own management behavior
        public virtual string ManageSystem()
        {
            return "Standard user session active.";
        }
    }
}