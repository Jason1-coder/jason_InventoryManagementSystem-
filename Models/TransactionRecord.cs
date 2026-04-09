namespace InventoryManagementSystem.Models
{
    public enum TransactionType
    {
        Restock,
        Deduction,
        Added,
        Updated,
        Deleted
    }

    public class TransactionRecord
    {
        private int _transactionId;
        private int _productId;
        private string _productName;
        private TransactionType _transactionType;
        private int _quantityChanged;
        private int _stockBefore;
        private int _stockAfter;
        private string _notes;
        private DateTime _timestamp;
        private string _performedBy;

        public int TransactionId
        {
            get => _transactionId;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Transaction ID must be positive.");
                _transactionId = value;
            }
        }

        public int ProductId { get => _productId; private set => _productId = value; }
        public string ProductName { get => _productName; private set => _productName = value ?? "N/A"; }
        public TransactionType Type { get => _transactionType; private set => _transactionType = value; }
        public int QuantityChanged { get => _quantityChanged; private set => _quantityChanged = value; }
        public int StockBefore { get => _stockBefore; private set => _stockBefore = value; }
        public int StockAfter { get => _stockAfter; private set => _stockAfter = value; }
        public string Notes { get => _notes; private set => _notes = value?.Trim() ?? string.Empty; }
        public DateTime Timestamp { get => _timestamp; private set => _timestamp = value; }
        public string PerformedBy { get => _performedBy; private set => _performedBy = value ?? "System"; }

        public TransactionRecord(int transactionId, int productId, string productName,
            TransactionType type, int quantityChanged, int stockBefore, int stockAfter,
            string notes, string performedBy)
        {
            TransactionId = transactionId;
            ProductId = productId;
            ProductName = productName;
            Type = type;
            QuantityChanged = quantityChanged;
            StockBefore = stockBefore;
            StockAfter = stockAfter;
            Notes = notes;
            Timestamp = DateTime.Now;
            PerformedBy = performedBy;
        }

        public override string ToString()
        {
            return $"[{TransactionId}] {Timestamp:yyyy-MM-dd HH:mm:ss} | " +
                   $"Product: {ProductName} (ID:{ProductId}) | " +
                   $"Type: {Type} | Qty Change: {QuantityChanged:+#;-#;0} | " +
                   $"Stock: {StockBefore} → {StockAfter} | " +
                   $"By: {PerformedBy} | Notes: {Notes}";
        }
    }
}
