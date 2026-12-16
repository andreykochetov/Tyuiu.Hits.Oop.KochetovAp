namespace InventoryApp.Models;

public enum OperationType
{
    Receipt,
    WriteOff
}

public class StockOperation
{
    public DateTime Date { get; set; }
    public string ProductName { get; set; } = "";
    public OperationType Type { get; set; }
    public int Quantity { get; set; }
    public string Comment { get; set; } = "";
}