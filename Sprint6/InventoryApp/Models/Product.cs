namespace InventoryApp.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; }

    public bool IsLowStock => Quantity <= MinQuantity;
    public decimal TotalValue => Price * Quantity;

    public virtual string Kind => "Обычный";
    public virtual string Details => "—";
}

public class PerishableProduct : Product
{
    public DateTime ExpirationDate { get; set; }

    public bool IsExpired => ExpirationDate.Date < DateTime.Today;

    public override string Kind => "Скоропортящийся";
    public override string Details => IsExpired
        ? $"Просрочен ({ExpirationDate:dd.MM.yyyy})"
        : $"Годен до {ExpirationDate:dd.MM.yyyy}";
}

public class ElectronicProduct : Product
{
    public int WarrantyMonths { get; set; }

    public override string Kind => "Электроника";
    public override string Details => $"Гарантия {WarrantyMonths} мес.";
}