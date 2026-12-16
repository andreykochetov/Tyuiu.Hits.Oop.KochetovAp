using InventoryApp.Models;

namespace InventoryApp.Services;

public class InventoryService : IInventoryService
{
    private readonly object sync = new();
    private readonly List<Product> products = new();
    private readonly List<Supply> supplies = new();
    private readonly List<StockOperation> operations = new();
    private int nextProductId = 1;
    private int nextSupplyId = 1;

    public event Action? InventoryChanged;
    public event Action<Product>? LowStockDetected;

    public InventoryService()
    {
        AddProduct(new Product { Name = "Бумага А4", Category = "Канцелярия", Price = 450, Quantity = 40, MinQuantity = 10 });
        AddProduct(new Product { Name = "Ручки синие", Category = "Канцелярия", Price = 25, Quantity = 120, MinQuantity = 30 });
        AddProduct(new PerishableProduct { Name = "Молоко 3.2%", Category = "Продукты", Price = 85, Quantity = 30, MinQuantity = 10, ExpirationDate = DateTime.Today.AddDays(7) });
        AddProduct(new ElectronicProduct { Name = "Клавиатура", Category = "Электроника", Price = 1900, Quantity = 15, MinQuantity = 5, WarrantyMonths = 12 });
        AddProduct(new ElectronicProduct { Name = "Мышь беспроводная", Category = "Электроника", Price = 1200, Quantity = 12, MinQuantity = 4, WarrantyMonths = 24 });
    }

    public IReadOnlyList<Product> Products
    {
        get { lock (sync) return products.ToList(); }
    }

    public IReadOnlyList<Supply> Supplies
    {
        get { lock (sync) return supplies.ToList(); }
    }

    public IReadOnlyList<StockOperation> Operations
    {
        get { lock (sync) return operations.ToList(); }
    }

    public IReadOnlyList<Product> LowStockProducts
    {
        get { lock (sync) return products.Where(p => p.IsLowStock).ToList(); }
    }

    public decimal TotalValue
    {
        get { lock (sync) return products.Sum(p => p.TotalValue); }
    }

    public Product AddProduct(Product product)
    {
        bool low;
        lock (sync)
        {
            product.Id = nextProductId++;
            products.Add(product);

            if (product.Quantity > 0)
            {
                operations.Add(new StockOperation
                {
                    Date = DateTime.Now,
                    ProductName = product.Name,
                    Type = OperationType.Receipt,
                    Quantity = product.Quantity,
                    Comment = "Начальный остаток"
                });
            }

            low = product.IsLowStock;
        }

        InventoryChanged?.Invoke();
        if (low) LowStockDetected?.Invoke(product);
        return product;
    }

    public bool RemoveProduct(int productId)
    {
        lock (sync)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return false;
            products.Remove(product);
        }

        InventoryChanged?.Invoke();
        return true;
    }

    public Supply? ReceiveSupply(int productId, int quantity, string supplier)
    {
        Supply supply;
        lock (sync)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null || quantity <= 0) return null;

            product.Quantity += quantity;

            supply = new Supply
            {
                Id = nextSupplyId++,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                Supplier = string.IsNullOrWhiteSpace(supplier) ? "Не указан" : supplier,
                Date = DateTime.Now
            };
            supplies.Add(supply);

            operations.Add(new StockOperation
            {
                Date = supply.Date,
                ProductName = product.Name,
                Type = OperationType.Receipt,
                Quantity = quantity,
                Comment = $"Поставка от {supply.Supplier}"
            });
        }

        InventoryChanged?.Invoke();
        return supply;
    }

    public bool WriteOff(int productId, int quantity, string reason)
    {
        Product? lowProduct = null;
        lock (sync)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null || quantity <= 0 || product.Quantity < quantity) return false;

            bool wasLow = product.IsLowStock;
            product.Quantity -= quantity;

            operations.Add(new StockOperation
            {
                Date = DateTime.Now,
                ProductName = product.Name,
                Type = OperationType.WriteOff,
                Quantity = quantity,
                Comment = string.IsNullOrWhiteSpace(reason) ? "Списание" : reason
            });

            if (!wasLow && product.IsLowStock) lowProduct = product;
        }

        InventoryChanged?.Invoke();
        if (lowProduct != null) LowStockDetected?.Invoke(lowProduct);
        return true;
    }
}