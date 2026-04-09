using InventoryManagementSystem.Helpers;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem
{
    class Program
    {
        private static readonly InventoryService _inventory = new();
        private static readonly AuthService _auth = new();

        static void Main(string[] args)
        {
            Console.Title = "Inventory Management System";
            _inventory.SeedDemoData();
            ShowWelcome();

            if (!LoginFlow())
            {
                ConsoleHelper.PrintError("Too many failed login attempts. Exiting.");
                return;
            }

            _inventory.SetCurrentUser(_auth.CurrentUser!.Username);
            MainMenuLoop();
        }

        // ─── WELCOME ──────────────────────────────────────────────────────────

        static void ShowWelcome()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════════╗
  ║         INVENTORY MANAGEMENT SYSTEM  v1.0               ║
  ║               CLI-Based Edition                         ║
  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            ConsoleHelper.PrintInfo("Default Credentials:");
            ConsoleHelper.PrintInfo("  Admin  → username: admin  | password: admin123");
            ConsoleHelper.PrintInfo("  Staff  → username: staff  | password: staff123");
            Console.WriteLine();
        }

        // ─── LOGIN ────────────────────────────────────────────────────────────

        static bool LoginFlow()
        {
            int attempts = 0;
            while (attempts < 3)
            {
                ConsoleHelper.PrintHeader("LOGIN");
                string username = ConsoleHelper.ReadInput("Username");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write("  Password: ");
                Console.ResetColor();
                string password = ReadPasswordMasked();

                if (_auth.Login(username, password))
                {
                    ConsoleHelper.PrintSuccess($"Welcome, {_auth.CurrentUser!.FullName}! (Role: {_auth.CurrentUser.Role})");
                    ConsoleHelper.Pause();
                    return true;
                }

                attempts++;
                ConsoleHelper.PrintError($"Invalid username or password. {3 - attempts} attempt(s) remaining.");
            }
            return false;
        }

        static string ReadPasswordMasked()
        {
            string password = string.Empty;
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }

        // ─── MAIN MENU ────────────────────────────────────────────────────────

        static void MainMenuLoop()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader($"MAIN MENU  |  User: {_auth.CurrentUser!.FullName} ({_auth.CurrentUser.Role})");
                Console.WriteLine();
                ConsoleHelper.PrintMenuOption("1", "Category Management");
                ConsoleHelper.PrintMenuOption("2", "Supplier Management");
                ConsoleHelper.PrintMenuOption("3", "Product Management");
                ConsoleHelper.PrintMenuOption("4", "Stock Operations");
                ConsoleHelper.PrintMenuOption("5", "Reports & Analytics");
                ConsoleHelper.PrintMenuOption("6", "Transaction History");
                Console.WriteLine();
                ConsoleHelper.PrintMenuOption("0", "Logout & Exit");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": CategoryMenu(); break;
                    case "2": SupplierMenu(); break;
                    case "3": ProductMenu(); break;
                    case "4": StockMenu(); break;
                    case "5": ReportsMenu(); break;
                    case "6": ViewTransactions(); break;
                    case "0":
                        _auth.Logout();
                        ConsoleHelper.PrintSuccess("Logged out successfully. Goodbye!");
                        return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option. Please try again.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        // ─── CATEGORY MENU ────────────────────────────────────────────────────

        static void CategoryMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader("CATEGORY MANAGEMENT");
                ConsoleHelper.PrintMenuOption("1", "Add Category");
                ConsoleHelper.PrintMenuOption("2", "View All Categories");
                ConsoleHelper.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": AddCategory(); break;
                    case "2": ViewCategories(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        static void AddCategory()
        {
            ConsoleHelper.PrintHeader("ADD CATEGORY");
            try
            {
                string name = ConsoleHelper.ReadInput("Category Name");
                string desc = ConsoleHelper.ReadInput("Description (optional)", false);
                _inventory.AddCategory(name, desc);
                ConsoleHelper.PrintSuccess($"Category '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        static void ViewCategories()
        {
            ConsoleHelper.PrintHeader("ALL CATEGORIES");
            var cats = _inventory.GetAllCategories();
            if (cats.Count == 0)
            {
                ConsoleHelper.PrintWarning("No categories found.");
            }
            else
            {
                foreach (var c in cats)
                    Console.WriteLine($"  {c}");
            }
            ConsoleHelper.Pause();
        }

        // ─── SUPPLIER MENU ────────────────────────────────────────────────────

        static void SupplierMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader("SUPPLIER MANAGEMENT");
                ConsoleHelper.PrintMenuOption("1", "Add Supplier");
                ConsoleHelper.PrintMenuOption("2", "View All Suppliers");
                ConsoleHelper.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": AddSupplier(); break;
                    case "2": ViewSuppliers(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        static void AddSupplier()
        {
            ConsoleHelper.PrintHeader("ADD SUPPLIER");
            try
            {
                string name = ConsoleHelper.ReadInput("Supplier Name");
                string contact = ConsoleHelper.ReadInput("Contact Person (optional)", false);
                string email = ConsoleHelper.ReadInput("Email (optional)", false);
                string phone = ConsoleHelper.ReadInput("Phone (optional)", false);
                _inventory.AddSupplier(name, contact, email, phone);
                ConsoleHelper.PrintSuccess($"Supplier '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        static void ViewSuppliers()
        {
            ConsoleHelper.PrintHeader("ALL SUPPLIERS");
            var suppliers = _inventory.GetAllSuppliers();
            if (suppliers.Count == 0)
            {
                ConsoleHelper.PrintWarning("No suppliers found.");
            }
            else
            {
                foreach (var s in suppliers)
                    Console.WriteLine($"  {s}");
            }
            ConsoleHelper.Pause();
        }

        // ─── PRODUCT MENU ─────────────────────────────────────────────────────

        static void ProductMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader("PRODUCT MANAGEMENT");
                ConsoleHelper.PrintMenuOption("1", "Add Product");
                ConsoleHelper.PrintMenuOption("2", "View All Products");
                ConsoleHelper.PrintMenuOption("3", "Search Product");
                ConsoleHelper.PrintMenuOption("4", "Update Product");
                ConsoleHelper.PrintMenuOption("5", "Delete Product");
                ConsoleHelper.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": ViewAllProducts(); break;
                    case "3": SearchProduct(); break;
                    case "4": UpdateProduct(); break;
                    case "5": DeleteProduct(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        static void AddProduct()
        {
            ConsoleHelper.PrintHeader("ADD PRODUCT");
            try
            {
                ViewCategories_Inline();
                ViewSuppliers_Inline();

                string name = ConsoleHelper.ReadInput("Product Name");
                string desc = ConsoleHelper.ReadInput("Description (optional)", false);
                decimal price = ConsoleHelper.ReadDecimal("Price (PHP)", 0);
                int qty = ConsoleHelper.ReadInt("Initial Stock Quantity", 0);
                int threshold = ConsoleHelper.ReadInt("Low Stock Threshold", 0);
                int catId = ConsoleHelper.ReadInt("Category ID", 1);
                int supId = ConsoleHelper.ReadInt("Supplier ID", 1);

                _inventory.AddProduct(name, desc, price, qty, threshold, catId, supId);
                ConsoleHelper.PrintSuccess($"Product '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        static void ViewAllProducts()
        {
            ConsoleHelper.PrintHeader("ALL PRODUCTS");
            var products = _inventory.GetAllProducts();
            if (products.Count == 0)
            {
                ConsoleHelper.PrintWarning("No products found.");
            }
            else
            {
                PrintProductTable(products);
            }
            ConsoleHelper.Pause();
        }

        static void SearchProduct()
        {
            ConsoleHelper.PrintHeader("SEARCH PRODUCT");
            string keyword = ConsoleHelper.ReadInput("Enter search keyword");
            var results = _inventory.SearchProducts(keyword);

            if (results.Count == 0)
                ConsoleHelper.PrintWarning($"No products found matching '{keyword}'.");
            else
            {
                ConsoleHelper.PrintSuccess($"{results.Count} product(s) found:");
                PrintProductTable(results);
            }
            ConsoleHelper.Pause();
        }

        static void UpdateProduct()
        {
            ConsoleHelper.PrintHeader("UPDATE PRODUCT");
            try
            {
                int id = ConsoleHelper.ReadInt("Enter Product ID to update", 1);
                var product = _inventory.GetProductById(id);
                if (product == null)
                {
                    ConsoleHelper.PrintError($"Product with ID {id} not found.");
                    ConsoleHelper.Pause();
                    return;
                }

                ConsoleHelper.PrintInfo($"Current: {product}");
                ConsoleHelper.PrintInfo("(Press Enter to keep current value)");
                Console.WriteLine();

                ViewCategories_Inline();
                ViewSuppliers_Inline();

                string name = PromptWithDefault("New Name", product.Name);
                string desc = PromptWithDefault("New Description", product.Description);
                string priceStr = PromptWithDefault("New Price", product.Price.ToString("F2"));
                string threshStr = PromptWithDefault("New Low Stock Threshold", product.LowStockThreshold.ToString());
                string catStr = PromptWithDefault("New Category ID", product.CategoryId.ToString());
                string supStr = PromptWithDefault("New Supplier ID", product.SupplierId.ToString());

                decimal price = decimal.TryParse(priceStr, out decimal p) ? p : product.Price;
                int threshold = int.TryParse(threshStr, out int t) ? t : product.LowStockThreshold;
                int catId = int.TryParse(catStr, out int c) ? c : product.CategoryId;
                int supId = int.TryParse(supStr, out int s) ? s : product.SupplierId;

                _inventory.UpdateProduct(id, name, desc, price, threshold, catId, supId);
                ConsoleHelper.PrintSuccess("Product updated successfully.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        static void DeleteProduct()
        {
            ConsoleHelper.PrintHeader("DELETE PRODUCT");
            try
            {
                int id = ConsoleHelper.ReadInt("Enter Product ID to delete", 1);
                var product = _inventory.GetProductById(id);
                if (product == null)
                {
                    ConsoleHelper.PrintError($"Product with ID {id} not found.");
                    ConsoleHelper.Pause();
                    return;
                }

                ConsoleHelper.PrintWarning($"You are about to delete: {product}");
                if (ConsoleHelper.Confirm("Are you sure?"))
                {
                    _inventory.DeleteProduct(id);
                    ConsoleHelper.PrintSuccess("Product deleted successfully.");
                }
                else
                {
                    ConsoleHelper.PrintInfo("Delete operation cancelled.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        // ─── STOCK MENU ───────────────────────────────────────────────────────

        static void StockMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader("STOCK OPERATIONS");
                ConsoleHelper.PrintMenuOption("1", "Restock Product");
                ConsoleHelper.PrintMenuOption("2", "Deduct Stock");
                ConsoleHelper.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": RestockProduct(); break;
                    case "2": DeductStock(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        static void RestockProduct()
        {
            ConsoleHelper.PrintHeader("RESTOCK PRODUCT");
            try
            {
                ViewAllProducts_Inline();
                int id = ConsoleHelper.ReadInt("Enter Product ID to restock", 1);
                var product = _inventory.GetProductById(id);
                if (product == null)
                {
                    ConsoleHelper.PrintError($"Product with ID {id} not found.");
                    ConsoleHelper.Pause();
                    return;
                }

                ConsoleHelper.PrintInfo($"Current Stock: {product.StockQuantity}");
                int qty = ConsoleHelper.ReadInt("Quantity to add", 1);
                string notes = ConsoleHelper.ReadInput("Notes (optional)", false);
                _inventory.RestockProduct(id, qty, notes);
                var updated = _inventory.GetProductById(id)!;
                ConsoleHelper.PrintSuccess($"Restocked! New stock: {updated.StockQuantity}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        static void DeductStock()
        {
            ConsoleHelper.PrintHeader("DEDUCT STOCK");
            try
            {
                ViewAllProducts_Inline();
                int id = ConsoleHelper.ReadInt("Enter Product ID", 1);
                var product = _inventory.GetProductById(id);
                if (product == null)
                {
                    ConsoleHelper.PrintError($"Product with ID {id} not found.");
                    ConsoleHelper.Pause();
                    return;
                }

                ConsoleHelper.PrintInfo($"Current Stock: {product.StockQuantity}");
                int qty = ConsoleHelper.ReadInt("Quantity to deduct", 1);
                string notes = ConsoleHelper.ReadInput("Notes (optional)", false);
                _inventory.DeductStock(id, qty, notes);
                var updated = _inventory.GetProductById(id)!;
                ConsoleHelper.PrintSuccess($"Stock deducted! New stock: {updated.StockQuantity}");

                if (updated.IsLowStock)
                    ConsoleHelper.PrintWarning($"⚠ LOW STOCK ALERT: '{updated.Name}' has only {updated.StockQuantity} units left!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.Pause();
        }

        // ─── REPORTS MENU ─────────────────────────────────────────────────────

        static void ReportsMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelper.PrintHeader("REPORTS & ANALYTICS");
                ConsoleHelper.PrintMenuOption("1", "Low Stock Items");
                ConsoleHelper.PrintMenuOption("2", "Total Inventory Value");
                ConsoleHelper.PrintMenuOption("3", "Full Inventory Summary");
                ConsoleHelper.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Select option");
                switch (choice)
                {
                    case "1": ShowLowStockItems(); break;
                    case "2": ShowTotalInventoryValue(); break;
                    case "3": ShowInventorySummary(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintWarning("Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        static void ShowLowStockItems()
        {
            ConsoleHelper.PrintHeader("LOW STOCK ITEMS");
            var lowStock = _inventory.GetLowStockProducts();
            if (lowStock.Count == 0)
            {
                ConsoleHelper.PrintSuccess("All products are adequately stocked.");
            }
            else
            {
                ConsoleHelper.PrintWarning($"{lowStock.Count} product(s) are at or below low stock threshold:");
                Console.WriteLine();
                PrintProductTable(lowStock);
            }
            ConsoleHelper.Pause();
        }

        static void ShowTotalInventoryValue()
        {
            ConsoleHelper.PrintHeader("TOTAL INVENTORY VALUE");
            decimal total = _inventory.GetTotalInventoryValue();
            var products = _inventory.GetAllProducts();

            Console.WriteLine();
            foreach (var p in products)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  {p.Name,-30} {p.StockQuantity,6} pcs x {p.Price,10:C}  = {p.TotalValue,12:C}");
                Console.ResetColor();
            }

            ConsoleHelper.PrintSeparator();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  {"TOTAL INVENTORY VALUE",-48} {total,12:C}");
            Console.ResetColor();
            ConsoleHelper.Pause();
        }

        static void ShowInventorySummary()
        {
            ConsoleHelper.PrintHeader("INVENTORY SUMMARY");
            var products = _inventory.GetAllProducts();
            var categories = _inventory.GetAllCategories();
            var suppliers = _inventory.GetAllSuppliers();
            var transactions = _inventory.GetAllTransactions();
            var lowStock = _inventory.GetLowStockProducts();
            decimal totalValue = _inventory.GetTotalInventoryValue();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Total Products     : {products.Count}");
            Console.WriteLine($"  Total Categories   : {categories.Count}");
            Console.WriteLine($"  Total Suppliers    : {suppliers.Count}");
            Console.WriteLine($"  Total Transactions : {transactions.Count}");
            Console.WriteLine($"  Low Stock Items    : {lowStock.Count}");
            Console.WriteLine($"  Total Value        : {totalValue:C}");
            Console.ResetColor();
            ConsoleHelper.Pause();
        }

        // ─── TRANSACTION HISTORY ──────────────────────────────────────────────

        static void ViewTransactions()
        {
            Console.Clear();
            ConsoleHelper.PrintHeader("TRANSACTION HISTORY");
            ConsoleHelper.PrintMenuOption("1", "View All Transactions");
            ConsoleHelper.PrintMenuOption("2", "View Transactions by Product");
            ConsoleHelper.PrintMenuOption("0", "Back");
            Console.WriteLine();

            string choice = ConsoleHelper.ReadInput("Select option");
            switch (choice)
            {
                case "1":
                    var all = _inventory.GetAllTransactions();
                    PrintTransactions(all);
                    break;
                case "2":
                    int pid = ConsoleHelper.ReadInt("Enter Product ID", 1);
                    var byProduct = _inventory.GetTransactionsByProduct(pid);
                    PrintTransactions(byProduct);
                    break;
                case "0":
                    return;
                default:
                    ConsoleHelper.PrintWarning("Invalid option.");
                    break;
            }
            ConsoleHelper.Pause();
        }

        // ─── DISPLAY HELPERS ──────────────────────────────────────────────────

        static void PrintProductTable(List<Product> products)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"ID",-5} {"Name",-25} {"Price",10} {"Stock",7} {"LowThresh",10} {"CatID",6} {"SupID",6} {"Status",-10}");
            Console.WriteLine(new string('-', 85));
            Console.ResetColor();

            foreach (var p in products)
            {
                Console.ForegroundColor = p.IsLowStock ? ConsoleColor.Red : ConsoleColor.White;
                Console.WriteLine($"  {p.ProductId,-5} {p.Name,-25} {p.Price,10:C} {p.StockQuantity,7} {p.LowStockThreshold,10} {p.CategoryId,6} {p.SupplierId,6} {(p.IsLowStock ? "⚠ LOW" : "OK"),-10}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static void PrintTransactions(List<TransactionRecord> records)
        {
            if (records.Count == 0)
            {
                ConsoleHelper.PrintWarning("No transactions found.");
                return;
            }

            Console.WriteLine();
            foreach (var t in records)
            {
                Console.ForegroundColor = t.Type switch
                {
                    TransactionType.Restock => ConsoleColor.Green,
                    TransactionType.Deduction => ConsoleColor.Yellow,
                    TransactionType.Deleted => ConsoleColor.Red,
                    _ => ConsoleColor.White
                };
                Console.WriteLine($"  {t}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static void ViewCategories_Inline()
        {
            var cats = _inventory.GetAllCategories();
            if (cats.Count == 0) return;
            ConsoleHelper.PrintInfo("Available Categories:");
            foreach (var c in cats)
                Console.WriteLine($"    {c}");
            Console.WriteLine();
        }

        static void ViewSuppliers_Inline()
        {
            var sups = _inventory.GetAllSuppliers();
            if (sups.Count == 0) return;
            ConsoleHelper.PrintInfo("Available Suppliers:");
            foreach (var s in sups)
                Console.WriteLine($"    {s}");
            Console.WriteLine();
        }

        static void ViewAllProducts_Inline()
        {
            var products = _inventory.GetAllProducts();
            if (products.Count == 0) return;
            ConsoleHelper.PrintInfo("Current Products:");
            foreach (var p in products)
                Console.WriteLine($"    [{p.ProductId}] {p.Name} | Stock: {p.StockQuantity} | Price: {p.Price:C}");
            Console.WriteLine();
        }

        static string PromptWithDefault(string prompt, string current)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"  {prompt} [{current}]: ");
            Console.ResetColor();
            string? input = Console.ReadLine()?.Trim();
            return string.IsNullOrWhiteSpace(input) ? current : input;
        }
    }
}
