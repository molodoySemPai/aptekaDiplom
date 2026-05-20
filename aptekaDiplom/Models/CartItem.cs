using System.ComponentModel.DataAnnotations;

namespace aptekaDiplom.Models;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public int MedicineId { get; set; }

    [Range(1, 100, ErrorMessage = "Количество должно быть от 1 до 100")]
    public int Quantity { get; set; } = 1;

    // Навигационные свойства
    public virtual Cart Cart { get; set; }
    public virtual Medicine Medicine { get; set; }
}