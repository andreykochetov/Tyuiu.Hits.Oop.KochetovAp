namespace InventoryApp.Models;

public class Supply
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public string Supplier { get; set; } = "";
    public DateTime Date { get; set; }
}