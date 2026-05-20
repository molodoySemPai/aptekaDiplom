using System.ComponentModel.DataAnnotations;

namespace aptekaDiplom.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public DateTime? PickupTime { get; set; }
    public string DeliveryAddress { get; set; }

    [Display(Name = "Статус заказа")]
    public string Status { get; set; } = "Новый";

    [Display(Name = "Итоговая сумма")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Комментарий")]
    public string Comment { get; set; }

    // Навигационные свойства
    public virtual ApplicationUser User { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; }
}