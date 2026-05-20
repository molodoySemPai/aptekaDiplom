namespace aptekaDiplom.Models;

public class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Навигационные свойства
    public virtual ApplicationUser User { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; }
}