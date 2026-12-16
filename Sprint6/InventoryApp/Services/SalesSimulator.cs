namespace InventoryApp.Services;

public class SalesSimulator : BackgroundService
{
    private readonly IInventoryService inventory;
    private readonly Random random = new();

    public SalesSimulator(IInventoryService inventory)
    {
        this.inventory = inventory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(7), stoppingToken);

            var available = inventory.Products.Where(p => p.Quantity > 0).ToList();
            if (available.Count == 0) continue;

            var product = available[random.Next(available.Count)];
            int quantity = Math.Min(product.Quantity, random.Next(1, 4));
            inventory.WriteOff(product.Id, quantity, "Продажа (симуляция)");
        }
    }
}