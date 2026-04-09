namespace InventoryManagementSystem.Models
{
    public enum UserRole
    {
        Admin,
        Staff
    }

    public class User
    {
        private int _userId;
        private string _username;
        private string _passwordHash;
        private string _fullName;
        private UserRole _role;

        public int UserId
        {
            get => _userId;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("User ID must be a positive integer.");
                _userId = value;
            }
        }

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim().ToLower();
            }
        }

        public string PasswordHash
        {
            get => _passwordHash;
            private set => _passwordHash = value;
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value.Trim();
            }
        }

        public UserRole Role
        {
            get => _role;
            set => _role = value;
        }

        public User(int userId, string username, string password, string fullName, UserRole role = UserRole.Staff)
        {
            UserId = userId;
            Username = username;
            PasswordHash = HashPassword(password);
            FullName = fullName;
            Role = role;
        }

        private static string HashPassword(string password)
        {
            // Simple hash for demo purposes (not production-safe)
            int hash = 0;
            foreach (char c in password)
                hash = (hash * 31) + c;
            return hash.ToString("X8");
        }

        public bool ValidatePassword(string password)
        {
            return PasswordHash == HashPassword(password);
        }

        public override string ToString()
        {
            return $"[{UserId}] {FullName} (@{Username}) - Role: {Role}";
        }
    }
}
