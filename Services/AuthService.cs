using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Services
{
    public class AuthService
    {
        private readonly List<User> _users = new();
        private int _nextUserId = 1;
        private User? _currentUser;

        public User? CurrentUser => _currentUser;
        public bool IsLoggedIn => _currentUser != null;
        public bool IsAdmin => _currentUser?.Role == UserRole.Admin;

        public AuthService()
        {
            // Seed default admin
            RegisterUser("admin", "admin123", "System Administrator", UserRole.Admin);
            RegisterUser("staff", "staff123", "Staff User", UserRole.Staff);
        }

        public void RegisterUser(string username, string password, string fullName, UserRole role = UserRole.Staff)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters.");
            if (_users.Exists(u => u.Username == username.Trim().ToLower()))
                throw new InvalidOperationException($"Username '{username}' is already taken.");

            var user = new User(_nextUserId++, username, password, fullName, role);
            _users.Add(user);
        }

        public bool Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username.Trim().ToLower());
            if (user == null || !user.ValidatePassword(password))
                return false;

            _currentUser = user;
            return true;
        }

        public void Logout() => _currentUser = null;

        public List<User> GetAllUsers() => new List<User>(_users);
    }
}
