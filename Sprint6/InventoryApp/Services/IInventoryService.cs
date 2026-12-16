using InventoryApp.Models;

namespace InventoryApp.Services;

public interface IInventoryService
{
    IReadOnlyList<Product> Products { get; }
    IReadOnlyList<Supply> Supplies { get; }
    IReadOnlyList<StockOperation> Operations { get; }
    IReadOnlyList<Product> LowStockProducts { get; }
    decimal TotalValue { get; }

    event Action? InventoryChanged;
    event Action<Product>? LowStockDetected;

    Product AddProduct(Product product);
    bool RemoveProduct(int productId);
    Supply? ReceiveSupply(int productId, int quantity, string supplier);
    bool WriteOff(int productId, int quantity, string reason);
}