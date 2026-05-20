namespace aptekaDiplom.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int MedicineId { get; set; }
    public string MedicineName { get; set; }
    public decimal PriceAtTime { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }

    // Навигационные свойства
    public virtual Order Order { get; set; }
    public virtual Medicine Medicine { get; set; }
}