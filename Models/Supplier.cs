namespace InventoryManagementSystem.Models
{
    public class Supplier
    {
        private int _supplierId;
        private string _name;
        private string _contactPerson;
        private string _email;
        private string _phone;

        public int SupplierId
        {
            get => _supplierId;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Supplier ID must be a positive integer.");
                _supplierId = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Supplier name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string ContactPerson
        {
            get => _contactPerson;
            set => _contactPerson = value?.Trim() ?? string.Empty;
        }

        public string Email
        {
            get => _email;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !value.Contains("@"))
                    throw new ArgumentException("Invalid email address format.");
                _email = value?.Trim() ?? string.Empty;
            }
        }

        public string Phone
        {
            get => _phone;
            set => _phone = value?.Trim() ?? string.Empty;
        }

        public Supplier(int supplierId, string name, string contactPerson = "", string email = "", string phone = "")
        {
            SupplierId = supplierId;
            Name = name;
            ContactPerson = contactPerson;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"[{SupplierId}] {Name} | Contact: {ContactPerson} | Email: {Email} | Phone: {Phone}";
        }
    }
}
