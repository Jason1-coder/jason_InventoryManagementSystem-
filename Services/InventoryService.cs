using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Services
{
    public class InventoryService
    {
        // In-memory storage using List<T>
        private readonly List<Category> _categories = new();
        private readonly List<Supplier> _suppliers = new();
        private readonly List<Product> _products = new();
        private readonly List<TransactionRecord> _transactions = new();

        private int _nextCategoryId = 1;
        private int _nextSupplierId = 1;
        private int _nextProductId = 1;
        private int _nextTransactionId = 1;

        private string _currentUser = "System";

        public void SetCurrentUser(string username) => _currentUser = username;

        // ─── CATEGORY ──────────────────────────────────────────────────────────

        public void AddCategory(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            bool exists = _categories.Exists(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (exists)
                throw new InvalidOperationException($"Category '{name}' already exists.");

            var category = new Category(_nextCategoryId++, name, description);
            _categories.Add(category);
        }

        public List<Category> GetAllCategories() => new List<Category>(_categories);

        public Category? GetCategoryById(int id) => _categories.Find(c => c.CategoryId == id);

        // ─── SUPPLIER ──────────────────────────────────────────────────────────

        public void AddSupplier(string name, string contactPerson, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");

            bool exists = _suppliers.Exists(s => s.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (exists)
                throw new InvalidOperationException($"Supplier '{name}' already exists.");

            var supplier = new Supplier(_nextSupplierId++, name, contactPerson, email, phone);
            _suppliers.Add(supplier);
        }

        public List<Supplier> GetAllSuppliers() => new List<Supplier>(_suppliers);

        public Supplier? GetSupplierById(int id) => _suppliers.Find(s => s.SupplierId == id);

        // ─── PRODUCT ───────────────────────────────────────────────────────────

        public void AddProduct(string name, string description, decimal price,
                               int stockQuantity, int lowStockThreshold, int categoryId, int supplierId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            if (_categories.Find(c => c.CategoryId == categoryId) == null)
                throw new InvalidOperationException($"Category with ID {categoryId} does not exist.");

            if (_suppliers.Find(s => s.SupplierId == supplierId) == null)
                throw new InvalidOperationException($"Supplier with ID {supplierId} does not exist.");

            bool exists = _products.Exists(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (exists)
                throw new InvalidOperationException($"Product '{name}' already exists.");

            var product = new Product(_nextProductId++, name, description, price,
                                      stockQuantity, lowStockThreshold, categoryId, supplierId);
            _products.Add(product);

            LogTransaction(product.ProductId, product.Name, TransactionType.Added,
                           stockQuantity, 0, stockQuantity, "Product added to inventory");
        }

        public List<Product> GetAllProducts() => new List<Product>(_products);

        public Product? GetProductById(int id) => _products.Find(p => p.ProductId == id);

        public List<Product> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllProducts();

            string kw = keyword.Trim().ToLower();
            return _products.FindAll(p =>
                p.Name.ToLower().Contains(kw) ||
                p.Description.ToLower().Contains(kw) ||
                p.ProductId.ToString() == kw);
        }

        public void UpdateProduct(int productId, string name, string description,
                                  decimal price, int lowStockThreshold, int categoryId, int supplierId)
        {
            var product = _products.Find(p => p.ProductId == productId)
                ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            if (_categories.Find(c => c.CategoryId == categoryId) == null)
                throw new InvalidOperationException($"Category with ID {categoryId} does not exist.");

            if (_suppliers.Find(s => s.SupplierId == supplierId) == null)
                throw new InvalidOperationException($"Supplier with ID {supplierId} does not exist.");

            // Check for name collision with another product
            bool nameConflict = _products.Exists(p =>
                p.ProductId != productId &&
                p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
            if (nameConflict)
                throw new InvalidOperationException($"Another product named '{name}' already exists.");

            product.Name = name;
            product.Description = description;
            product.Price = price;
            product.LowStockThreshold = lowStockThreshold;
            product.CategoryId = categoryId;
            product.SupplierId = supplierId;

            LogTransaction(product.ProductId, product.Name, TransactionType.Updated,
                           0, product.StockQuantity, product.StockQuantity, "Product details updated");
        }

        public void DeleteProduct(int productId)
        {
            var product = _products.Find(p => p.ProductId == productId)
                ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            _products.Remove(product);

            LogTransaction(productId, product.Name, TransactionType.Deleted,
                           -product.StockQuantity, product.StockQuantity, 0, "Product deleted from inventory");
        }

        public void RestockProduct(int productId, int quantity, string notes = "")
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = _products.Find(p => p.ProductId == productId)
                ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            int before = product.StockQuantity;
            product.StockQuantity += quantity;

            LogTransaction(product.ProductId, product.Name, TransactionType.Restock,
                           quantity, before, product.StockQuantity,
                           string.IsNullOrWhiteSpace(notes) ? "Restock" : notes);
        }

        public void DeductStock(int productId, int quantity, string notes = "")
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");

            var product = _products.Find(p => p.ProductId == productId)
                ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            if (product.StockQuantity < quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.StockQuantity}, Requested: {quantity}");

            int before = product.StockQuantity;
            product.StockQuantity -= quantity;

            LogTransaction(product.ProductId, product.Name, TransactionType.Deduction,
                           -quantity, before, product.StockQuantity,
                           string.IsNullOrWhiteSpace(notes) ? "Stock deduction" : notes);
        }

        // ─── TRANSACTION ───────────────────────────────────────────────────────

        public List<TransactionRecord> GetAllTransactions() => new List<TransactionRecord>(_transactions);

        public List<TransactionRecord> GetTransactionsByProduct(int productId) =>
            _transactions.FindAll(t => t.ProductId == productId);

        // ─── REPORTS ───────────────────────────────────────────────────────────

        public List<Product> GetLowStockProducts() => _products.FindAll(p => p.IsLowStock);

        public decimal GetTotalInventoryValue() =>
            _products.Count == 0 ? 0 : _products.Sum(p => p.TotalValue);

        // ─── PRIVATE HELPERS ───────────────────────────────────────────────────

        private void LogTransaction(int productId, string productName, TransactionType type,
                                    int qtyChanged, int before, int after, string notes)
        {
            var record = new TransactionRecord(
                _nextTransactionId++, productId, productName,
                type, qtyChanged, before, after, notes, _currentUser);
            _transactions.Add(record);
        }

        // ─── SEED DATA ─────────────────────────────────────────────────────────

        public void SeedDemoData()
        {
            // Categories
            AddCategory("Electronics", "Electronic devices and accessories");
            AddCategory("Office Supplies", "Stationery and office items");
            AddCategory("Food & Beverage", "Consumable food and drink items");

            // Suppliers
            AddSupplier("TechCorp", "Juan Dela Cruz", "juan@techcorp.com", "09171234567");
            AddSupplier("OfficeWorld", "Maria Santos", "maria@officeworld.com", "09281234567");
            AddSupplier("FreshGoods", "Pedro Reyes", "pedro@freshgoods.com", "09391234567");

            // Products
            AddProduct("USB-C Charging Cable", "1-meter braided cable", 299.00m, 50, 10, 1, 1);
            AddProduct("Wireless Mouse", "2.4GHz optical mouse", 799.00m, 25, 5, 1, 1);
            AddProduct("Ballpen (Blue)", "0.5mm ballpoint pen", 15.00m, 200, 50, 2, 2);
            AddProduct("A4 Bond Paper (500s)", "80gsm white paper", 250.00m, 30, 10, 2, 2);
            AddProduct("Mineral Water (500ml)", "Purified drinking water", 20.00m, 5, 10, 3, 3);
        }
    }
}
